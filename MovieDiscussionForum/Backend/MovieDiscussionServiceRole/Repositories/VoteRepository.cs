using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Table;
using MovieDiscussionServiceRole.AzureStorage;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MovieDiscussionServiceRole.Repositories
{
    public class VoteRepository
    {
        private readonly CloudTable _table;

        public VoteRepository()
        {
            // Pokušaj da pročitaš connection string iz web.config
            var connectionString = System.Configuration.ConfigurationManager.AppSettings["DataConnectionString"];

            // Ako nije definisan, koristi lokalni storage emulator
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                connectionString = "UseDevelopmentStorage=true";
            }

            var storageAccount = CloudStorageAccount.Parse(connectionString);
            var client = storageAccount.CreateCloudTableClient();
            _table = client.GetTableReference("DiscussionVotes");

            // Kreiraj tabelu ako ne postoji
            _table.CreateIfNotExistsAsync().Wait();
        }

        public VoteRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                connectionString = "UseDevelopmentStorage=true";

            var storageAccount = CloudStorageAccount.Parse(connectionString);
            var client = storageAccount.CreateCloudTableClient();
            _table = client.GetTableReference("DiscussionVotes");
            _table.CreateIfNotExistsAsync().Wait();
        }

        public async Task SetVoteAsync(string discussionId, string userEmail, int vote)
        {
            var entity = new VoteTableEntity(discussionId, userEmail, vote);
            var op = TableOperation.InsertOrReplace(entity);
            await _table.ExecuteAsync(op);
        }

        public async Task<int?> GetUserVoteAsync(string discussionId, string userEmail)
        {
            var op = TableOperation.Retrieve<VoteTableEntity>(discussionId, userEmail);
            var res = await _table.ExecuteAsync(op);
            if (res.Result is VoteTableEntity entity)
                return entity.Vote;
            return null;
        }

        public async Task<List<VoteTableEntity>> GetVotesForDiscussionAsync(string discussionId)
        {
            var query = new TableQuery<VoteTableEntity>().Where(
                TableQuery.GenerateFilterCondition("PartitionKey", QueryComparisons.Equal, discussionId)
            );

            var result = new List<VoteTableEntity>();
            TableContinuationToken token = null;
            do
            {
                var seg = await _table.ExecuteQuerySegmentedAsync(query, token);
                result.AddRange(seg.Results); // ovo je OK jer VoteTableEntity već ima Vote
                token = seg.ContinuationToken;
            } while (token != null);

            return result;
        }

        public async Task<List<VoteTableEntity>> GetAllVotesAsync()
        {
            var query = new TableQuery<VoteTableEntity>();
            var list = new List<VoteTableEntity>();
            TableContinuationToken token = null;

            do
            {
                var seg = await _table.ExecuteQuerySegmentedAsync(query, token);
                list.AddRange(seg.Results);
                token = seg.ContinuationToken;
            } while (token != null);

            return list;
        }
    }
}
