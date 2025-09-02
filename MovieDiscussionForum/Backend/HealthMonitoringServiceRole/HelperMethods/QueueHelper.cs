using Microsoft.Azure;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Queue;
using Microsoft.WindowsAzure.Storage.Table;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using HealthMonitoringServiceRole.Entities;
using HealthMonitoringServiceRole.Repositories;

namespace HealthMonitoringServiceRole.HelperMethods
{
    public class QueueHelper
    {
        public static CloudQueue GetQueueReference(string queueName)
        {
            var storageAccount = CloudStorageAccount.Parse(
                CloudConfigurationManager.GetSetting("DataConnectionString"));

            var queueClient = storageAccount.CreateCloudQueueClient();
            var queue = queueClient.GetQueueReference(queueName.ToLowerInvariant());
            queue.CreateIfNotExists();
            return queue;
        }

        // DTO za alert poruku (JSON u 'emails' queue)
        private sealed class AlertEmailWorkItem
        {
            public string To { get; set; }
            public string ServiceName { get; set; }
            public DateTime WhenUtc { get; set; }
            public string Error { get; set; }
        }

        /// <summary>
        /// Overload zbog kompatibilnosti sa postojećim pozivima.
        /// Pozovi bez izmjena i dobićeš ServiceName="HealthMonitoringService".
        /// </summary>
        public static Task EnqueueAlertEmailsAsync(AlertEmailRepository alertRepo, CloudQueue queue)
            => EnqueueAlertEmailsAsync(alertRepo, queue, "HealthMonitoringService", null);

        /// <summary>
        /// Poziva se kada je servis NOT_OK. Enqueue-uje alert poruke za sve adrese
        /// koje još nisu obilježene kao poslane (IsEmailReceived=false).
        /// Koristi optimističku konkurentnost (ETag) da spriječi dupli enqueue.
        /// </summary>
        public static async Task EnqueueAlertEmailsAsync(
            AlertEmailRepository alertRepo,
            CloudQueue queue,
            string failingServiceName,
            string error)
        {
            try
            {
                List<AlertEmailEntity> emails = await alertRepo.GetAllEmailsAsync();
                int count = 0;

                foreach (var email in emails)
                {
                    if (email == null || string.IsNullOrWhiteSpace(email.EmailAddress))
                        continue;

                    if (email.IsEmailReceived)
                        continue;

                    // VAŽNO: ne diramo ETag — ostaje onaj iz read-a radi konkurentnosti
                    email.IsEmailReceived = true;

                    try
                    {
                        // Ako je neko drugi već setovao flag, ovdje će pasti 412 i preskačemo taj mail.
                        var updateOp = TableOperation.Replace(email);
                        await alertRepo.GetTable().ExecuteAsync(updateOp);

                        // JSON payload (preporučeno)
                        var payload = new AlertEmailWorkItem
                        {
                            To = email.EmailAddress,
                            ServiceName = string.IsNullOrWhiteSpace(failingServiceName) ? "HealthMonitoringService" : failingServiceName,
                            WhenUtc = DateTime.UtcNow,
                            Error = error
                        };

                        var msg = new CloudQueueMessage(JsonConvert.SerializeObject(payload));
                        await queue.AddMessageAsync(msg);

                        count++;
                    }
                    catch (StorageException ex) when (ex.RequestInformation?.HttpStatusCode == 412)
                    {
                        Trace.TraceInformation($"[QUEUE] {email.EmailAddress} already handled by another instance.");
                    }
                }

                Trace.TraceInformation($"[QUEUE] Enqueued {count} alert email(s) for {failingServiceName} -> {queue.Uri}");
            }
            catch (Exception ex)
            {
                Trace.TraceError($"[QUEUE] Failed to enqueue alert emails: {ex.Message}");
            }
        }
    }
}