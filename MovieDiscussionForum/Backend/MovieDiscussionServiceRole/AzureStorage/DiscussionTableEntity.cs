using Microsoft.WindowsAzure.Storage.Table;
using MovieDiscussionServiceRole.Entities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MovieDiscussionServiceRole.AzureStorage
{
    public class DiscussionTableEntity : TableEntity
    {
        public DiscussionTableEntity() { }

        public DiscussionTableEntity(Discussion discussion) 
        {
            PartitionKey = "Discussion";
            RowKey = discussion.DiscussionId ?? Guid.NewGuid().ToString();
            MovieId = discussion.MovieId;   
            AuthorId = discussion.AuthorId;   
            PositiveGrades = discussion.PositiveGrades;
            NegativeGrades = discussion.NegativeGrades;
			CreatedAt = discussion.CreatedAt.Kind == DateTimeKind.Utc
					? discussion.CreatedAt
					: DateTime.UtcNow;
			CommentsCount = discussion.DiscussionComments?.Count ?? 0;
			FollowersCount = discussion.DiscussionFollowers?.Count ?? 0;
		}

        public string MovieId { get; set; }
        public string AuthorId { get; set; }

		public int PositiveGrades { get; set; }
		public int NegativeGrades { get; set; }
        public DateTime CreatedAt { get; set; }
		public int CommentsCount { get; set; }
		public int FollowersCount { get; set; }
	}
}