using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MovieDiscussionServiceRole.DTO
{
    public class DiscussionDetailsWithUserStateDto
    {
        public string Id { get; set; }           // RowKey diskusije
        public string MovieId { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public string Year { get; set; }
        public string Duration { get; set; }
        public string Synopsis { get; set; }
        public string ImageUrl { get; set; }
        public string IMDBGrade { get; set; }
        public int PositiveVotesCount { get; set; }
        public int NegativeVotesCount { get; set; }

        // Ovo je korisnički kontekst
        public bool? UserVote { get; set; } // true = like, false = dislike, null = nije glasao
        public bool IsFollowedByCurrentUser { get; set; }
    }
}