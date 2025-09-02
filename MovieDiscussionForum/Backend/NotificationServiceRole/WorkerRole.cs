using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using DotNetEnv;
using Microsoft.WindowsAzure.ServiceRuntime;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Queue;
using Microsoft.WindowsAzure.Storage.Table;
using Newtonsoft.Json;
using NotificationServiceRole.DTO;
using NotificationServiceRole.Entities;
using NotificationServiceRole.Services;
using NotificationServiceRole.Services.NotificationServiceRole.Services;
using NotificationServiceRole.Server;

namespace NotificationServiceRole
{
	public class WorkerRole : RoleEntryPoint
	{
		// ==== nazivi resursa (po tvojim tabelama) ====
		private const string NotificationsQueueName = "notifications";
		private const string PoisonQueueName = "notifications-poison";
		private const string CommentTableName = "Comments";
		private const string FollowerTableName = "DiscussionFollowers";
		private const string LogTableName = "NotificationLog";

		private const int VisibilityTimeoutSeconds = 60;
		private const int MaxDequeueCount = 5;

		// ==== Azure klijenti ====
		private CloudQueue _queue;
		private CloudQueue _poisonQueue;
		private CloudTable _commentTable;
		private CloudTable _followerTable;
		private CloudTable _logTable;

		// ==== Email ====
		private IEmailSender _emailSender;

		private readonly CancellationTokenSource _cts = new CancellationTokenSource();
		private readonly ManualResetEvent _runCompleteEvent = new ManualResetEvent(false);

		// ===== HealthSMonitoringServiceRole ======
		private NotificationsServer _server;

		public override bool OnStart()
		{
			// 1) .env (radi lokalno i u bin folderu)
			var baseDir = AppDomain.CurrentDomain.BaseDirectory;
			var envPath = System.IO.Path.Combine(baseDir, ".env");
			if (System.IO.File.Exists(envPath)) Env.Load(envPath); else Env.Load();

			// 2) mrežne postavke
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
			ServicePointManager.DefaultConnectionLimit = 48;

			// 3) Konfig
			var storageConn = GetSetting("DataConnectionString");
			var smtpHost = GetSetting("SmtpHost") ?? "smtp.gmail.com";
			var smtpPort = int.Parse(GetSetting("SmtpPort") ?? "587");
			var smtpSsl = bool.Parse(GetSetting("SmtpSsl") ?? "true");
			var smtpUser = GetSetting("SmtpUser");
			var smtpPass = GetSetting("SmtpPass");
			var fromEmail = GetSetting("FromEmail") ?? smtpUser;

			// 4) Azure Storage klijenti
			var account = CloudStorageAccount.Parse(storageConn);
			var qClient = account.CreateCloudQueueClient();
			var tClient = account.CreateCloudTableClient();

			_queue = qClient.GetQueueReference(NotificationsQueueName);
			_poisonQueue = qClient.GetQueueReference(PoisonQueueName);
			_commentTable = tClient.GetTableReference(CommentTableName);
			_followerTable = tClient.GetTableReference(FollowerTableName);
			_logTable = tClient.GetTableReference(LogTableName);

			_queue.CreateIfNotExists();
			_poisonQueue.CreateIfNotExists();
			_commentTable.CreateIfNotExists();
			_followerTable.CreateIfNotExists();
			_logTable.CreateIfNotExists();

            //HealthSMonitoringServiceRole *******************
            _server = new NotificationsServer();
            _server.Open();

            // 5) Email sender (SMTP)
            _emailSender = new SmtpEmailSender(smtpHost, smtpPort, smtpSsl, smtpUser, smtpPass, fromEmail);

			var result = base.OnStart();
			Trace.TraceInformation("NotificationServiceRole has been started");
			return result;
		}

		public override void Run()
		{
			Trace.TraceInformation("NotificationServiceRole is running");
			try
			{
				RunAsync(_cts.Token).Wait();
			}
			finally
			{
				_runCompleteEvent.Set();
			}
		}

		public override void OnStop()
		{
			Trace.TraceInformation("NotificationServiceRole is stopping");
			_cts.Cancel();
			_runCompleteEvent.WaitOne();
            try { _server?.Close(); } catch { /* ignore */ }
            base.OnStop();
			Trace.TraceInformation("NotificationServiceRole has stopped");
		}

		private async Task RunAsync(CancellationToken token)
		{
			while (!token.IsCancellationRequested)
			{
				try
				{
					var messages = await _queue.GetMessagesAsync(
						16,
						TimeSpan.FromSeconds(VisibilityTimeoutSeconds),
						null, null);

					if (messages == null || !messages.Any())
					{
						await Task.Delay(750, token);
						continue;
					}

					foreach (var msg in messages)
					{
						await HandleMessageAsync(msg);
					}
				}
				catch (OperationCanceledException) { }
				catch (Exception ex)
				{
					Trace.TraceError("Run loop error: {0}", ex);
					await Task.Delay(1500, token);
				}
			}
		}

		private async Task HandleMessageAsync(CloudQueueMessage msg)
		{
			CommentNotificationMessage payload = null;

			try
			{
				payload = JsonConvert.DeserializeObject<CommentNotificationMessage>(msg.AsString);
				if (payload == null || string.IsNullOrWhiteSpace(payload.CommentId) || string.IsNullOrWhiteSpace(payload.DiscussionId))
					throw new InvalidOperationException("Invalid queue payload.");

				// 1) Učitaj comment (PK=Comment_{discussionId}, RK=commentId)
				var pk = "Comment_" + payload.DiscussionId;
				var retrieve = TableOperation.Retrieve<CommentEntity>(pk, payload.CommentId);
				var res = await _commentTable.ExecuteAsync(retrieve);
				var comment = res.Result as CommentEntity;
				if (comment == null)
					throw new InvalidOperationException($"Comment not found. PK={pk}, RK={payload.CommentId}");

				// 2) Učitaj followere (PK=discussionId)
				var recipients = await GetFollowerEmailsAsync(payload.DiscussionId);

				// opcionalno: ne šalji autoru (UserId = email u tvojoj šemi)
				if (!string.IsNullOrWhiteSpace(comment.UserId))
					recipients = recipients.Where(e => !e.Equals(comment.UserId, StringComparison.OrdinalIgnoreCase)).ToList();

				// 3) Pošalji mail
				var subject = "Novi komentar na diskusiji";
				var body =
$@"Postavljen je novi komentar:

""{comment.Text}""

Diskusija: {payload.DiscussionId}
Komentar:  {payload.CommentId}
";
				if (recipients.Count > 0)
					await _emailSender.SendAsync(recipients, subject, body);

				// 4) Log
				await InsertLogAsync(new NotificationLogEntity
				{
					PartitionKey = DateTime.UtcNow.ToString("yyyyMMdd"),
					RowKey = Guid.NewGuid().ToString("N"),
					DiscussionId = payload.DiscussionId,
					CommentId = payload.CommentId,
					SentCount = recipients.Count,
					SentAtIso = DateTime.UtcNow.ToString("o"),
					Error = null
				});

				// 5) Obriši poruku
				await _queue.DeleteMessageAsync(msg);
			}
			catch (Exception ex)
			{
				Trace.TraceError("HandleMessage failed (deq={0}): {1} | body={2}", msg.DequeueCount, ex.Message, msg.AsString);

				if (msg.DequeueCount >= MaxDequeueCount)
				{
					await _poisonQueue.AddMessageAsync(new CloudQueueMessage(msg.AsString));
					await _queue.DeleteMessageAsync(msg);

					await InsertLogAsync(new NotificationLogEntity
					{
						PartitionKey = DateTime.UtcNow.ToString("yyyyMMdd"),
						RowKey = Guid.NewGuid().ToString("N"),
						DiscussionId = payload?.DiscussionId,
						CommentId = payload?.CommentId,
						SentCount = 0,
						SentAtIso = DateTime.UtcNow.ToString("o"),
						Error = "Poisoned: " + ex.Message
					});
				}
				// u suprotnom ostavimo poruku — nakon visibility timeouta ponovo će se zadužiti
			}
		}

		private async Task<List<string>> GetFollowerEmailsAsync(string discussionId)
		{
			var list = new List<string>();
			var filter = TableQuery.GenerateFilterCondition("PartitionKey", QueryComparisons.Equal, discussionId);
			var query = new TableQuery<DiscussionFollowerEntity>().Where(filter);

			TableContinuationToken token = null;
			do
			{
				var seg = await _followerTable.ExecuteQuerySegmentedAsync(query, token);
				token = seg.ContinuationToken;

				foreach (var e in seg.Results)
				{
					// email je u RowKey, a postoji i UserEmail kolona
					var email = string.IsNullOrWhiteSpace(e.UserEmail) ? e.RowKey : e.UserEmail;
					if (!string.IsNullOrWhiteSpace(email))
						list.Add(email);
				}
			} while (token != null);

			return list.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
		}

		private async Task InsertLogAsync(NotificationLogEntity log)
		{
			var op = TableOperation.Insert(log);
			await _logTable.ExecuteAsync(op);
		}

		private static string GetSetting(string key)
		{
			// redoslijed: ENV (.env) -> App.config -> .cscfg (RoleEnvironment)
			var env = Environment.GetEnvironmentVariable(key);
			if (!string.IsNullOrEmpty(env)) return env;

			var app = ConfigurationManager.AppSettings[key];
			if (!string.IsNullOrEmpty(app)) return app;

			try
			{
				if (RoleEnvironment.IsAvailable)
					return RoleEnvironment.GetConfigurationSettingValue(key);
			}
			catch { /* key možda ne postoji u .csdef — ignore */ }

			return null;
		}
	}
}
