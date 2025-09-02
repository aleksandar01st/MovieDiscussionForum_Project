using Microsoft.WindowsAzure.Storage.Table;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MovieDiscussionServiceRole.AzureStorage
{
    public class VoteTableEntity : TableEntity
    {
        public VoteTableEntity() { }

        public VoteTableEntity(string discussionId, string userEmail, int vote)
        {
            PartitionKey = discussionId;
            RowKey = userEmail;
            UserEmail = userEmail;
            Vote = vote;
            UpdatedAt = DateTime.UtcNow;
        }

        public string UserEmail { get; set; } // dodat UserEmail
        public int Vote { get; set; } // 1 = like, -1 = dislike
        public DateTime UpdatedAt { get; set; }
    }
}