using Microsoft.WindowsAzure.Storage.Table;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationServiceRole.Entities
{
	public class DiscussionFollowerEntity : TableEntity
	{
		public string UserEmail { get; set; }  // u tvom dumpu postoji ova kolona
		public string FollowedAt { get; set; } // opciono
	}
}
