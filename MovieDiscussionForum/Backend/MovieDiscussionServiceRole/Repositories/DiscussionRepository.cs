using Microsoft.Azure;
using Microsoft.WindowsAzure.Storage.Table;
using Microsoft.WindowsAzure.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MovieDiscussionServiceRole.Entities;
using MovieDiscussionServiceRole.AzureStorage;
using System.Threading.Tasks;

namespace MovieDiscussionServiceRole.Repositories
{
	public class DiscussionRepository
	{
		private readonly CloudTable _table;
		private readonly CloudTable _votes;
		private readonly CloudTable _followers;

		public DiscussionRepository()
		{
			var storageAccount = CloudStorageAccount.Parse(CloudConfigurationManager.GetSetting("DataConnectionString"));
			var client = new CloudTableClient(new Uri(storageAccount.TableEndpoint.AbsoluteUri), storageAccount.Credentials);
			_table = client.GetTableReference("Discussions");
			_table.CreateIfNotExists();

			_votes = client.GetTableReference("Votes");  //ovu tabelu koristimo da bi mogla biti na diskusiji
														 //samo jedna reakcija korisnika(da moze ili pozitivna ili negativna, ne oboje)
			_votes.CreateIfNotExists();

			_followers = client.GetTableReference("DiscussionFollowers");
			_followers.CreateIfNotExists();
		}

		public IQueryable<DiscussionTableEntity> RetrieveAllDiscussions()
		{
			var results = from g in _table.CreateQuery<DiscussionTableEntity>()
						  where g.PartitionKey == "Discussion"
						  select g;
			return results;
		}
		public async Task CreateDiscussionAsync(Discussion discussion)
		{
            var insert = TableOperation.Insert(new DiscussionTableEntity(discussion));
            await _table.ExecuteAsync(insert);
        }

		public async Task<List<DiscussionTableEntity>> GetByMovieIdAsync(string movieId)
		{
			var pkFilter = TableQuery.GenerateFilterCondition(
				"PartitionKey", QueryComparisons.Equal, "Discussion");

			var mvFilter = TableQuery.GenerateFilterCondition(
				"MovieId", QueryComparisons.Equal, movieId);

			var filter = TableQuery.CombineFilters(pkFilter, TableOperators.And, mvFilter);

			var query = new TableQuery<DiscussionTableEntity>().Where(filter);

			var results = new List<DiscussionTableEntity>();
			TableContinuationToken token = null;
			do
			{
				var segment = await _table.ExecuteQuerySegmentedAsync(query, token);
				results.AddRange(segment.Results);
				token = segment.ContinuationToken;
			} while (token != null);

			return results; // List<DiscussionTableEntity>
		}


		public async Task<DiscussionTableEntity> GetByIdAsync(string discussionId)
		{
			var op = TableOperation.Retrieve<DiscussionTableEntity>("Discussion", discussionId);
			var res = await _table.ExecuteAsync(op);
			return res.Result as DiscussionTableEntity;
		}

		public async Task<bool> TryReplaceAsync(DiscussionTableEntity entity)
		{
			try
			{
				var op = TableOperation.Replace(entity); // koristi ETag iz Retrieve-a
				var res = await _table.ExecuteAsync(op);
				return res.HttpStatusCode == 204 || res.HttpStatusCode == 200;
			}
			catch (StorageException ex) when (ex.RequestInformation?.HttpStatusCode == 412)
			{
				return false; // ETag conflict
			}
		}

		#region Vote logika
		public async Task<DiscussionVoteTableEntity> GetVoteAsync(string discussionId, string userId)
		{
			var op = TableOperation.Retrieve<DiscussionVoteTableEntity>(discussionId, userId);
			var res = await _votes.ExecuteAsync(op);
			return res.Result as DiscussionVoteTableEntity;
		}

		public async Task UpsertVoteAsync(DiscussionVoteTableEntity vote, int newVote)
		{
			vote.Vote = newVote;               // +1 ili -1
			vote.UpdatedAt = DateTime.UtcNow;
			var op = TableOperation.InsertOrReplace(vote);
			await _votes.ExecuteAsync(op);
		}
		#endregion


		#region Follow and Unfollow logic
		public async Task<DiscussionFollowerTableEntity> GetFollowerAsync(string discussionId, string userId)
		{
			var op = TableOperation.Retrieve<DiscussionFollowerTableEntity>(discussionId, userId);
			var res = await _followers.ExecuteAsync(op);
			return res.Result as DiscussionFollowerTableEntity;
		}

		public async Task<bool> InsertFollowerAsync(DiscussionFollowerTableEntity e)
		{
			// Insert (ne upsert) da bismo znali je li nov (409 znači već postoji)
			try
			{
				var op = TableOperation.Insert(e);
				var res = await _followers.ExecuteAsync(op);
				return res.HttpStatusCode == 204 || res.HttpStatusCode == 200;
			}
			catch (StorageException ex) when (ex.RequestInformation != null && ex.RequestInformation.HttpStatusCode == 409)
			{
				return false; // već postoji
			}
		}

		public async Task<bool> DeleteFollowerAsync(string discussionId, string userId)
		{
			var existing = await GetFollowerAsync(discussionId, userId);
			if (existing == null) return false;

			var op = TableOperation.Delete(existing);
			var res = await _followers.ExecuteAsync(op);
			return res.HttpStatusCode == 204 || res.HttpStatusCode == 200;
		}

		#endregion


		#region Search Discussions
		public async Task<List<MovieTableEntity>> SearchMoviesAsync(string title, string genre)
		{
			string filter = TableQuery.GenerateFilterCondition("PartitionKey", QueryComparisons.Equal, "Movie");
			if (!string.IsNullOrWhiteSpace(title))
			{
				var f = TableQuery.GenerateFilterCondition("Title", QueryComparisons.Equal, title);
				filter = TableQuery.CombineFilters(filter, TableOperators.And, f);
			}
			if (!string.IsNullOrWhiteSpace(genre))
			{
				var f = TableQuery.GenerateFilterCondition("Genre", QueryComparisons.Equal, genre);
				filter = TableQuery.CombineFilters(filter, TableOperators.And, f);
			}

			var query = new TableQuery<MovieTableEntity>().Where(filter);

			var list = new List<MovieTableEntity>();
			TableContinuationToken token = null;
			do
			{
				var seg = await _table.ExecuteQuerySegmentedAsync(query, token);
				list.AddRange(seg.Results);
				token = seg.ContinuationToken;
			} while (token != null);

			return list;
		}
        #endregion


        #region Get All Discussions
        public async Task<List<DiscussionTableEntity>> GetAllDiscussionsAsync()
		{
			var pkFilter = TableQuery.GenerateFilterCondition("PartitionKey", QueryComparisons.Equal, "Discussion");
			var query = new TableQuery<DiscussionTableEntity>().Where(pkFilter);

			var list = new List<DiscussionTableEntity>();
			TableContinuationToken token = null;
			do
			{
				var seg = await _table.ExecuteQuerySegmentedAsync(query, token);
				list.AddRange(seg.Results);
				token = seg.ContinuationToken;
			} while (token != null);

			return list;
		}
        #endregion

        #region Logic for deleting discussion, its votes and followers, it also calls function from comment repository for deleting its comments
        public async Task<bool> DeleteDiscussionAsync(string discussionId)
        {
            // Uvijek prvo Retrieve da imamo ispravan ETag
            var existing = await GetByIdAsync(discussionId);
            if (existing == null) return false;

            var op = TableOperation.Delete(existing);
            var res = await _table.ExecuteAsync(op);
            return res.HttpStatusCode == 204 || res.HttpStatusCode == 200;
        }

        // Sve glasove (Votes) za datu diskusiju obriši (PK = discussionId)
        public async Task<int> DeleteAllVotesForDiscussionAsync(string discussionId)
        {
            var pkFilter = TableQuery.GenerateFilterCondition("PartitionKey", QueryComparisons.Equal, discussionId);
            var query = new TableQuery<DiscussionVoteTableEntity>().Where(pkFilter);

            int deleted = 0;
            TableContinuationToken token = null;
            do
            {
                var seg = await _votes.ExecuteQuerySegmentedAsync(query, token);
                token = seg.ContinuationToken;

                foreach (var v in seg.Results)
                {
                    var del = TableOperation.Delete(v);
                    var res = await _votes.ExecuteAsync(del);
                    if (res.HttpStatusCode == 204 || res.HttpStatusCode == 200) deleted++;
                }
            } while (token != null);

            return deleted;
        }

        // Sve followere (DiscussionFollowers) za datu diskusiju obriši (PK = discussionId)
        public async Task<int> DeleteAllFollowersForDiscussionAsync(string discussionId)
        {
            var pkFilter = TableQuery.GenerateFilterCondition("PartitionKey", QueryComparisons.Equal, discussionId);
            var query = new TableQuery<DiscussionFollowerTableEntity>().Where(pkFilter);

            int deleted = 0;
            TableContinuationToken token = null;
            do
            {
                var seg = await _followers.ExecuteQuerySegmentedAsync(query, token);
                token = seg.ContinuationToken;

                foreach (var f in seg.Results)
                {
                    var del = TableOperation.Delete(f);
                    var res = await _followers.ExecuteAsync(del);
                    if (res.HttpStatusCode == 204 || res.HttpStatusCode == 200) deleted++;
                }
            } while (token != null);

            return deleted;
        }
        #endregion

    }
}