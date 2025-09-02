using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Queue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace MovieDiscussionServiceRole.Helpers
{
    public class NotificationsQueue
    {
        public static async Task EnqueueCommentIdAsync(string storageConnection, string queueName, string commentId)
        {
            var acc = CloudStorageAccount.Parse(storageConnection);
            var client = acc.CreateCloudQueueClient();
            var q = client.GetQueueReference(queueName);
            await q.CreateIfNotExistsAsync();

            await q.AddMessageAsync(new CloudQueueMessage(commentId));
        }
    }
}