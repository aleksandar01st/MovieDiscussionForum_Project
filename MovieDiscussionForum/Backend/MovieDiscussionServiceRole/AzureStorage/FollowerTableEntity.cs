using Microsoft.WindowsAzure.Storage.Table;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MovieDiscussionServiceRole.AzureStorage
{
    public class FollowerTableEntity : TableEntity
    {
        public FollowerTableEntity() { }

        public FollowerTableEntity(string discussionId, string userEmail)
        {
            PartitionKey = discussionId;
            RowKey = userEmail;
            UserEmail = userEmail;
            FollowedAt = DateTime.UtcNow;
        }

        public string UserEmail { get; set; }
        public DateTime FollowedAt { get; set; }
    }
}