using Microsoft.WindowsAzure.Storage.Table;
using MovieDiscussionServiceRole.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MovieDiscussionServiceRole.AzureStorage
{
    public class MovieTableEntity : TableEntity
    {
        public MovieTableEntity() { }

        public MovieTableEntity(Movie movie)
        {
            PartitionKey = "Movie";
            RowKey = movie.MovieId ?? Guid.NewGuid().ToString();
			Title = movie.Title;
            Year = movie.Year;
            Genre = movie.Genre;
            IMDBGrade = movie.IMDBGrade;
            Synopsis = movie.Synopsis;
            Duration = movie.Duration;
            MovieImageUrl = movie.MovieImageUrl;
        }
		public string Title { get; set; }
        public string Year { get; set; }
        public string Genre { get; set; }
        public string IMDBGrade { get; set; }
        public string Synopsis { get; set; }
        public string Duration { get; set; }
        public string MovieImageUrl { get; set; }
    }
}