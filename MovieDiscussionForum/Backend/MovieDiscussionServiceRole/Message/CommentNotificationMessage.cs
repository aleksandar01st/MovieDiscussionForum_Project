using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MovieDiscussionServiceRole.Message
{
    public class CommentNotificationMessage
    {
        public string CommentId { get; set; } = string.Empty;
    }
}