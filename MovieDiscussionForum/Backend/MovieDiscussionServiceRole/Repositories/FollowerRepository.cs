using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Table;
using MovieDiscussionServiceRole.AzureStorage;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MovieDiscussionServiceRole.Repositories
{
    public class FollowerRepository
    {
        private readonly CloudTable _table;

        public FollowerRepository()
        {
            // Uzmi connection string iz Web.config ili fallback za lokalni razvoj
            var connectionString = System.Configuration.ConfigurationManager.AppSettings["DataConnectionString"];
            if (string.IsNullOrEmpty(connectionString))
            {
                // fallback za lokalni razvoj (Azurite emulator)
                connectionString = "UseDevelopmentStorage=true";
            }

            var storageAccount = CloudStorageAccount.Parse(connectionString);
            var client = storageAccount.CreateCloudTableClient();
            _table = client.GetTableReference("DiscussionFollowers");
            _table.CreateIfNotExistsAsync().Wait();
        }

        public FollowerRepository(string connectionString)
        {
            if (string.IsNullOrEmpty(connectionString))
                connectionString = "UseDevelopmentStorage=true";

            var storageAccount = CloudStorageAccount.Parse(connectionString);
            var client = storageAccount.CreateCloudTableClient();
            _table = client.GetTableReference("DiscussionFollowers");
            _table.CreateIfNotExistsAsync().Wait();
        }

        public async Task FollowAsync(string discussionId, string userEmail)
        {
            var entity = new FollowerTableEntity(discussionId, userEmail);
            var op = TableOperation.InsertOrReplace(entity);
            await _table.ExecuteAsync(op);
        }

        public async Task UnfollowAsync(string discussionId, string userEmail)
        {
            var op = TableOperation.Retrieve<FollowerTableEntity>(discussionId, userEmail);
            var res = await _table.ExecuteAsync(op);
            if (res.Result is FollowerTableEntity entity)
            {
                await _table.ExecuteAsync(TableOperation.Delete(entity));
            }
        }

        public async Task<bool> IsUserFollowingAsync(string discussionId, string userEmail)
        {
            var op = TableOperation.Retrieve<FollowerTableEntity>(discussionId, userEmail);
            var res = await _table.ExecuteAsync(op);
            return res.Result != null;
        }

        public async Task<List<FollowerTableEntity>> GetFollowersAsync(string discussionId)
        {
            var query = new TableQuery<FollowerTableEntity>()
                .Where(TableQuery.GenerateFilterCondition("PartitionKey", QueryComparisons.Equal, discussionId));

            var result = new List<FollowerTableEntity>();
            TableContinuationToken token = null;

            do
            {
                var seg = await _table.ExecuteQuerySegmentedAsync(query, token);
                result.AddRange(seg.Results);
                token = seg.ContinuationToken;
            } while (token != null);

            return result;
        }

        public async Task<List<DiscussionFollowerTableEntity>> GetAllFollowersAsync()
        {
            var query = new TableQuery<DiscussionFollowerTableEntity>();
            var result = new List<DiscussionFollowerTableEntity>();
            TableContinuationToken token = null;

            do
            {
                var seg = await _table.ExecuteQuerySegmentedAsync(query, token);
                result.AddRange(seg.Results);
                token = seg.ContinuationToken;
            } while (token != null);

            return result;
        }
    }
}
