using Microsoft.WindowsAzure.Storage.Table;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MovieDiscussionServiceRole.AzureStorage
{
	public class DiscussionVoteTableEntity : TableEntity
	{
		public DiscussionVoteTableEntity() { }
		public DiscussionVoteTableEntity(string discussionId, string userId)
		{
			PartitionKey = discussionId; // PK = DiscussionId
			RowKey = userId;             // RK = UserId/Email
		}
		public int Vote { get; set; }        // +1 (up) / -1 (down)
		public DateTime UpdatedAt { get; set; }
	}
}