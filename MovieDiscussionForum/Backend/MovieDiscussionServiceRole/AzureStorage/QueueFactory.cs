using Microsoft.WindowsAzure.Storage.Queue;
using Microsoft.WindowsAzure.Storage;
using MovieDiscussionServiceRole.Message;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace MovieDiscussionServiceRole.AzureStorage
{
    public class QueueFactory
    {
        public static async Task EnqueueCommentAsync(string dataConnectionString, string queueName, object payload)
        {
            var account = CloudStorageAccount.Parse(dataConnectionString);
            var client = account.CreateCloudQueueClient();
            var queue = client.GetQueueReference(queueName);
            await queue.CreateIfNotExistsAsync();

            var json = JsonConvert.SerializeObject(payload);
            await queue.AddMessageAsync(new CloudQueueMessage(json));
        }
    }
}