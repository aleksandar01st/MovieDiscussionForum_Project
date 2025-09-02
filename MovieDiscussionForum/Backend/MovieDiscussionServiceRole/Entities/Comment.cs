using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MovieDiscussionServiceRole.Entities
{
    public class Comment
    {
        public string CommentId { get; set; }
        public string Text { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string DiscussionId { get; set; }
		public DateTime CreatedAt { get; set; }
	}
}