using MovieDiscussionServiceRole.DTO;
using MovieDiscussionServiceRole.Repositories;
using MovieDiscussionServiceRole.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Cors;


namespace MovieDiscussionServiceRole.Controllers
{
	[EnableCors(origins: "*", headers: "*", methods: "*")]
	public class MovieController:	ApiController	
    {
		private readonly MovieService movieService;


		public MovieController()
		{
			var movieRepository = new MovieRepository();
			var blobRepository = new MoviePictureBlobRepository();
			movieService = new MovieService(movieRepository, blobRepository);
		}


		#region Get all movies
		[HttpGet]
		[Route("api/movies")]
		public async Task<IHttpActionResult> GetAll()
		{
			var movies = await movieService.GetAllMoviesAsync();
			return Ok(movies);
		}
		#endregion

		#region Create Movie
		[HttpPost]
		[Route("api/movies/create")]
		public async Task<IHttpActionResult> Create()
		{
			var dto = new CreateMovieDTO
			{
				Title = HttpContext.Current.Request.Form["title"],
				Year = HttpContext.Current.Request.Form["year"],
				Genre = HttpContext.Current.Request.Form["genre"],
				IMDBGrade = HttpContext.Current.Request.Form["imdbGrade"] ?? HttpContext.Current.Request.Form["IMDBGrade"],
				Synopsis = HttpContext.Current.Request.Form["synopsis"],
				Duration = HttpContext.Current.Request.Form["duration"],
				MovieImageUrl = HttpContext.Current.Request.Files["movieImageUrl"]
			};

			var result = await movieService.CreateMovie(dto);

			if (result.Success)
				return Ok("Movie created successfully.");
			else
				return Content(HttpStatusCode.BadRequest, result);
		}
		#endregion


		#region Update Movie
		[HttpPut]
		[Route("api/movies/update/{id}")] // npr. /api/movies/update/6f3c1d2e0a2b4c5d8e9f123456789abc
		public async Task<IHttpActionResult> Update(string id)
		{
			var req = HttpContext.Current.Request;

			var dto = new UpdateMovieDTO
			{
				Title = req.Form["title"],                       
				Year = req.Form["year"],                       
				Genre = req.Form["genre"],                       
				IMDBGrade = req.Form["imdbGrade"] ?? req.Form["IMDBGrade"], 
				Synopsis = req.Form["synopsis"],                   
				Duration = req.Form["duration"],                   
				MovieImageUrl = req.Files["movieImageUrl"]               
			};

			var result = await movieService.UpdateMovieAsync(id, dto);

			return result.Success
				? (IHttpActionResult)Ok("Movie updated.")
				: Content(HttpStatusCode.BadRequest, result);
		}
		#endregion


		#region Delete Movie
		[HttpDelete]
		[Route("api/movies/delete/{id}")]
		public async Task<IHttpActionResult> Delete(string id)
		{
			var result = await movieService.DeleteMovieByIdAsync(id);

			return result.Success
				? (IHttpActionResult)Ok("Movie deleted.")
				: Content(HttpStatusCode.BadRequest, result);
		}
		#endregion


	}
}