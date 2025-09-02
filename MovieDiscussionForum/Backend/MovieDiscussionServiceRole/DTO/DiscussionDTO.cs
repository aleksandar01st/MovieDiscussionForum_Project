using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MovieDiscussionServiceRole.DTO
{
    public class DiscussionDTO
    {
        public string DiscussionId { get; set; }
        public string MovieId { get; set; }
        public string AuthorId { get; set; }
        public int PositiveGrades { get; set; }
        public int NegativeGrades { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CommentsCount { get; set; }  
        public int FollowersCount { get; set; }
    }
}