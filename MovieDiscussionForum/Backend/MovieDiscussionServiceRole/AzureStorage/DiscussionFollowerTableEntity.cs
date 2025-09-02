using Microsoft.WindowsAzure.Storage.Table;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MovieDiscussionServiceRole.AzureStorage
{
	public class DiscussionFollowerTableEntity:TableEntity
	{
		public DiscussionFollowerTableEntity() { }

		public DiscussionFollowerTableEntity(string discussionId, string userId)
		{
			PartitionKey = discussionId; // PK = DiscussionId
			RowKey = userId;             // RK = UserId/Email
		}

		public string UserEmail { get; set; }   
		public DateTime FollowedAt { get; set; }
		
	}
}