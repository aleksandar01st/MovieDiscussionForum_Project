using Microsoft.Azure;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Table;
using MovieDiscussionServiceRole.AzureStorage;
using MovieDiscussionServiceRole.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace MovieDiscussionServiceRole.Repositories
{
    public class CommentRepository
    {
        private readonly CloudTable _table;

        public CommentRepository()
        {
            var storageAccount = CloudStorageAccount.Parse(
                CloudConfigurationManager.GetSetting("DataConnectionString")
            );
            var client = new CloudTableClient(new Uri(storageAccount.TableEndpoint.AbsoluteUri), storageAccount.Credentials);
            _table = client.GetTableReference("Comments");
            _table.CreateIfNotExists();
        }

        public async Task CreateCommentAsync(Comment comment)
        {
            var insert = TableOperation.Insert(new CommentTableEntity(comment));
            await _table.ExecuteAsync(insert);
        }

        public async Task<List<CommentTableEntity>> GetCommentsForDiscussionAsync(string discussionId)
        {
            var pk = "Comment_" + discussionId;

            var filter = TableQuery.GenerateFilterCondition("PartitionKey", QueryComparisons.Equal, pk);
            var query = new TableQuery<CommentTableEntity>().Where(filter);

            var results = new List<CommentTableEntity>();
            TableContinuationToken token = null;

            do
            {
                var segment = await _table.ExecuteQuerySegmentedAsync(query, token);
                results.AddRange(segment.Results);
                token = segment.ContinuationToken;
            } while (token != null);

            return results.OrderBy(c => c.CreatedAt).ToList();
        }

        public async Task<int> DeleteAllByDiscussionIdAsync(string discussionId)
        {
            var partitionKey = $"Comment_{discussionId}";

            var filter = TableQuery.GenerateFilterCondition("PartitionKey", QueryComparisons.Equal, partitionKey);
            var query = new TableQuery<CommentTableEntity>().Where(filter);

            int totalDeleted = 0;
            TableContinuationToken token = null;

            do
            {
                var segment = await _table.ExecuteQuerySegmentedAsync(query, token);
                token = segment.ContinuationToken;

                // brisanje u batch-ovima do 100 stavki (sve imaju isti PK)
                var list = segment.Results;
                for (int i = 0; i < list.Count; i += 100)
                {
                    var batch = new TableBatchOperation();
                    foreach (var e in list.Skip(i).Take(100))
                        batch.Delete(e); // koristi njihov ETag

                    if (batch.Count > 0)
                    {
                        var resp = await _table.ExecuteBatchAsync(batch);
                        // status 202/204 su ok; većina SDK-ova vraća 204
                        totalDeleted += resp.Count(r => r.HttpStatusCode == 200 || r.HttpStatusCode == 204);
                    }
                }

            } while (token != null);

            return totalDeleted;
        }
    }
}
