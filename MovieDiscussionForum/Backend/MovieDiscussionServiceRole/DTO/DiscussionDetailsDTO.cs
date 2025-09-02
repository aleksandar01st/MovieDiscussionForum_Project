using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MovieDiscussionServiceRole.DTO
{
    public class DiscussionDetailsDTO
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Year { get; set; }
        public string Genre { get; set; }
        public double IMDBGrade { get; set; }
        public string Synopsis { get; set; }
        public string Duration { get; set; }
        public string ImageUrl { get; set; }
        public string MovieId { get; set; }
        public string AuthorId { get; set; }
    }
}