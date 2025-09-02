using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MovieDiscussionServiceRole.Entities
{
    public class Movie
    {
        public string MovieId { get; set; }
		public string Title { get; set; }
        public string Year { get; set; }
        public string Genre { get; set; }
        public string IMDBGrade { get; set; }
        public string Synopsis { get; set; }
        public string Duration { get; set; }
        public string MovieImageUrl { get; set; }

	}
}