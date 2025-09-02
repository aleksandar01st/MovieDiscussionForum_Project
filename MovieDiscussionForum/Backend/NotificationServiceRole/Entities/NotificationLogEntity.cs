using Microsoft.WindowsAzure.Storage.Table;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationServiceRole.Entities
{
	public class NotificationLogEntity : TableEntity
	{
		public string DiscussionId { get; set; }
		public string CommentId { get; set; }
		public int SentCount { get; set; }
		public string SentAtIso { get; set; }
		public string Error { get; set; } // ako bude problema
	}
}
