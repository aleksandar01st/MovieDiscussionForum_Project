using Microsoft.WindowsAzure.Storage.Table;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationServiceRole.Entities
{
	public class CommentEntity : TableEntity
	{
		public string Text { get; set; }
		public string UserId { get; set; }
		public string DiscussionId { get; set; }   // imaš je i kao kolonu
		public string CreatedAt { get; set; }      // ili DateTime? ako si tako upisao
	}
}
