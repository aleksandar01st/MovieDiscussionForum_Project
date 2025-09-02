using HealthMonitoringServiceRole.HelperMethods;
using HealthMonitoringServiceRole.Repositories;
using Microsoft.Azure;
using Microsoft.WindowsAzure;
using Microsoft.WindowsAzure.Diagnostics;
using Microsoft.WindowsAzure.ServiceRuntime;
using Microsoft.WindowsAzure.Storage.Queue;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading;
using System.Threading.Tasks;

namespace HealthMonitoringServiceRole
{
    public class WorkerRole : RoleEntryPoint
    {
        private readonly CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        private readonly ManualResetEvent runCompleteEvent = new ManualResetEvent(false);

        private AlertEmailRepository alertRepo;
        private HealthCheckRepository checkRepo;

        // queues
        private CloudQueue queue;       // "emails"
        private CloudQueue poisonQueue; // "emails-poison"

        // smtp config
        private string smtpHost;
        private int smtpPort;
        private bool smtpSsl;
        private string smtpUser;
        private string smtpPass;
        private string fromEmail;

        // consumer settings
        private const int EmailsVisibilitySecs = 60;
        private const int EmailsMaxDequeue = 5;

        public override void Run()
        {
            Trace.TraceInformation("HealthMonitoringServiceRole is running");
            try
            {
                RunAsync(cancellationTokenSource.Token).Wait();
            }
            finally
            {
                runCompleteEvent.Set();
            }
        }

        public override bool OnStart()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.DefaultConnectionLimit = 12;

            alertRepo = new AlertEmailRepository();
            checkRepo = new HealthCheckRepository();

            // queues
            queue = QueueHelper.GetQueueReference("emails");
            poisonQueue = QueueHelper.GetQueueReference("emails-poison");
            queue.CreateIfNotExists();
            poisonQueue.CreateIfNotExists();

            // SMTP iz App.config / ServiceConfiguration.*.cscfg / ENV
            smtpHost = CloudConfigurationManager.GetSetting("SmtpHost") ?? "smtp.gmail.com";
            smtpPort = int.TryParse(CloudConfigurationManager.GetSetting("SmtpPort"), out var p) ? p : 587;
            smtpSsl = bool.TryParse(CloudConfigurationManager.GetSetting("SmtpSsl"), out var ssl) ? ssl : true;
            smtpUser = CloudConfigurationManager.GetSetting("SmtpUser");
            smtpPass = CloudConfigurationManager.GetSetting("SmtpPass");
            fromEmail = CloudConfigurationManager.GetSetting("FromEmail") ?? smtpUser;

            // reset flagova na startu (tako si već radila)
            alertRepo.ResetAllEmailStatusesAsync().Wait();

            Trace.TraceInformation($"HealthMonitoringService has been started. EmailsQueue={queue.Uri}");
            return base.OnStart();
        }

        public override void OnStop()
        {
            Trace.TraceInformation("HealthMonitoringServiceRole is stopping");
            cancellationTokenSource.Cancel();
            runCompleteEvent.WaitOne();
            base.OnStop();
            Trace.TraceInformation("HealthMonitoringServiceRole has stopped");
        }

        private async Task RunAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                // 1) health checkovi — tvoje helper metode pune red "emails" kad je NOT_OK
                var movieDisucssionCheck = HealthCheckHelper.CheckMovieDiscussionServiceAsync(checkRepo, alertRepo, queue);
                var notificationCheck = HealthCheckHelper.CheckNotificationServiceAsync(checkRepo, alertRepo, queue);
                await Task.WhenAll(movieDisucssionCheck, notificationCheck);

                // 2) CONSUMER: pošalji alert mejlove iz reda "emails"
                await ProcessAlertEmailsAsync(token);

                await Task.Delay(4000, token);
            }
        }

        // === čita poruke iz 'emails' i šalje mejlove; neuspešne ide u 'emails-poison'
        private async Task ProcessAlertEmailsAsync(CancellationToken token)
        {
            var msgs = await queue.GetMessagesAsync(16, TimeSpan.FromSeconds(EmailsVisibilitySecs), null, null);
            if (msgs == null || !msgs.Any()) return;

            foreach (var msg in msgs)
            {
                try
                {
                    var wi = TryParseWorkItem(msg.AsString);
                    if (wi == null || string.IsNullOrWhiteSpace(wi.To))
                        throw new InvalidOperationException("Invalid alert email payload.");

                    var subject = $"[ALERT] {wi.ServiceName ?? "Service"} NOT_OK";
                    var body =
                $@"Health check je pao.
				Servis:  {wi.ServiceName ?? "N/A"}
				Vrijeme: {(wi.WhenUtc == default ? DateTime.UtcNow : wi.WhenUtc):o} (UTC)
				Detalji: {wi.Error ?? "N/A"}";

                    await SendEmailAsync(new List<string> { wi.To }, subject, body);

                    await queue.DeleteMessageAsync(msg);
                    Trace.TraceInformation($"[ALERT] sent to {wi.To} for {wi.ServiceName}");
                }
                catch (Exception ex)
                {
                    Trace.TraceError($"[ALERT] fail (deq={msg.DequeueCount}): {ex.Message}");
                    if (msg.DequeueCount >= EmailsMaxDequeue)
                    {
                        await poisonQueue.AddMessageAsync(new CloudQueueMessage(msg.AsString));
                        await queue.DeleteMessageAsync(msg);
                        Trace.TraceWarning("[ALERT] message moved to poison queue");
                    }
                    // inače: poruka će se vratiti nakon visibility timeout-a
                }
            }
        }

        // payload može biti JSON (preporučeno) ili plain string (samo email) — podržano oboje
        private static AlertEmailWorkItem TryParseWorkItem(string s)
        {
            try
            {
                var wi = JsonConvert.DeserializeObject<AlertEmailWorkItem>(s);
                if (wi != null && !string.IsNullOrWhiteSpace(wi.To)) return wi;
            }
            catch { /* ignore */ }

            if (!string.IsNullOrWhiteSpace(s))
                return new AlertEmailWorkItem { To = s, ServiceName = "HealthMonitoringService", WhenUtc = DateTime.UtcNow };

            return null;
        }

        private async Task SendEmailAsync(List<string> to, string subject, string body)
        {
            if (string.IsNullOrWhiteSpace(smtpHost) || string.IsNullOrWhiteSpace(fromEmail))
                throw new InvalidOperationException("SMTP is not configured.");

            using (var client = new SmtpClient(smtpHost, smtpPort))
            {
                client.EnableSsl = smtpSsl;
                if (!string.IsNullOrWhiteSpace(smtpUser))
                    client.Credentials = new NetworkCredential(smtpUser, smtpPass);

                using (var mail = new MailMessage())
                {
                    mail.From = new MailAddress(fromEmail);
                    foreach (var addr in to.Distinct(StringComparer.OrdinalIgnoreCase))
                        mail.To.Add(addr);

                    mail.Subject = subject;
                    mail.Body = body;
                    mail.IsBodyHtml = false;

                    await client.SendMailAsync(mail);
                }
            }
        }

        // DTO unutar klase (da ne dodaješ novi fajl)
        private sealed class AlertEmailWorkItem
        {
            public string To { get; set; }
            public string ServiceName { get; set; }
            public DateTime WhenUtc { get; set; }
            public string Error { get; set; }
        }
    }
}