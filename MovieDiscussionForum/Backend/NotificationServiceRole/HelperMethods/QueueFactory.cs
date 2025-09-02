using Microsoft.WindowsAzure.Storage.Queue;
using Microsoft.WindowsAzure.Storage;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationServiceRole.HelperMethods
{
	public static class QueueFactory
	{
		public static async Task EnqueueCommentAsync(string storageConnection, string queueName, object payload)
		{
			var acc = CloudStorageAccount.Parse(storageConnection);
			var client = acc.CreateCloudQueueClient();
			var q = client.GetQueueReference(queueName);
			await q.CreateIfNotExistsAsync();

			var body = JsonConvert.SerializeObject(payload);
			await q.AddMessageAsync(new CloudQueueMessage(body));
		}
	}

}
