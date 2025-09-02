using Microsoft.WindowsAzure.Storage.Table;
using MovieDiscussionServiceRole.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MovieDiscussionServiceRole.AzureStorage
{
    public class CommentTableEntity : TableEntity
    {
        public CommentTableEntity() { }

        public CommentTableEntity(Comment comment)
        {
            PartitionKey = $"Comment_{comment.DiscussionId}";
            RowKey = comment.CommentId.ToString() ?? Guid.NewGuid().ToString();
            Text = comment.Text;
            UserId = comment.UserId;
            UserName = comment.UserName;
            DiscussionId = comment.DiscussionId;
			CreatedAt = comment.CreatedAt == default(DateTime) ? DateTime.UtcNow : comment.CreatedAt;
		}

        public string Text { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
		public string DiscussionId { get; set; }
		public DateTime CreatedAt { get; set; }


	}
}