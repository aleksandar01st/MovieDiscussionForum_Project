using Microsoft.Azure;
using Microsoft.WindowsAzure.Storage.Table;
using Microsoft.WindowsAzure.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MovieDiscussionServiceRole.AzureStorage;
using System.Threading.Tasks;
using MovieDiscussionServiceRole.Entities;

namespace MovieDiscussionServiceRole.Repositories
{
	public class MovieRepository
	{
		private readonly CloudTable _table;

		public MovieRepository()
		{
			var storageAccount = CloudStorageAccount.Parse(CloudConfigurationManager.GetSetting("DataConnectionString"));
			var client = new CloudTableClient(new Uri(storageAccount.TableEndpoint.AbsoluteUri), storageAccount.Credentials);
			_table = client.GetTableReference("Movies");
			_table.CreateIfNotExists();
		}

		#region Create Movie
		public async Task CreateMovieAsync(Movie newMovie)
        {
			var insert = TableOperation.Insert(new MovieTableEntity(newMovie));
			await _table.ExecuteAsync(insert);
		}
		#endregion



		#region Get Movies
		public async Task<List<MovieTableEntity>> GetAllMoviesAsync()
		{
			var filter = TableQuery.GenerateFilterCondition("PartitionKey", QueryComparisons.Equal, "Movie");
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


		#region Get Movie by Id
		public async Task<MovieTableEntity> GetMovieByIdAsync(string id)
        {
            var query = new TableQuery<MovieTableEntity>().Where(TableQuery.GenerateFilterCondition("RowKey", QueryComparisons.Equal, id));

            var segment = await _table.ExecuteQuerySegmentedAsync(query, null);
            return segment.Results.FirstOrDefault();
        }
		#endregion


		#region Update Movie
		public async Task UpdateMovieAsync(MovieTableEntity updatedMovie)
        {
            var operation = TableOperation.Replace(updatedMovie);
            await _table.ExecuteAsync(operation);
        }
		#endregion


		#region Delete Movie
		public async Task DeleteMovieAsync(MovieTableEntity entity)
		{
			var operation = TableOperation.Delete(entity);
			await _table.ExecuteAsync(operation);
		}
		#endregion


		#region SearchMovies
		public async Task<List<MovieTableEntity>> SearchMoviesAsync(string title, string genre)
		{
			// uvijek filtriramo PK da ne skeniramo sve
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

		public IQueryable<MovieTableEntity> SearchMovies(string title, string genre)
		{
			var query = _table.CreateQuery<MovieTableEntity>().Where(m => m.PartitionKey == "Movie");

			if (!string.IsNullOrEmpty(title))
			{
				query = query.Where(m => m.Title.Contains(title));
			}
			if (!string.IsNullOrEmpty(genre))
			{
				query = query.Where(m => m.Genre.Contains(genre));
			}

			return query.AsQueryable();
		}
		#endregion

	}
}