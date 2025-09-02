using Microsoft.WindowsAzure.Storage.Queue;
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

    public class DiscussionController : ApiController
    {
        private readonly DiscussionService discussionService;

        private readonly CommentService commentService;
		private readonly VoteRepository voteRepository;
		private readonly FollowerRepository	followerRepository;
        private readonly MovieService movieService;
        private readonly UserRepository userRepository;

        private CloudQueue queue;
		public DiscussionController()
		{
			var discussionRepo = new DiscussionRepository();
			var movieRepo = new MovieRepository();
            var blobRepo = new MoviePictureBlobRepository();
			var voteRepo = new VoteRepository();
			var followerRepo = new FollowerRepository();
            var commentRepo = new CommentRepository();
            userRepository = new UserRepository();
            movieService = new MovieService();
            discussionService = new DiscussionService(discussionRepo, movieRepo, blobRepo, voteRepo, followerRepo, commentRepo);
		}

		#region Kreiranje diskusije o postojecem filmu
		//ovo je ukoliko korisnik pravi diskusiju o vec postojecem filmu iz tabele
		[HttpPost]
		[Route("api/discussions/create")]
		public async Task<IHttpActionResult> Create()
		{
			var ci = (ClaimsIdentity)User.Identity;
			var authorId =
				ci.FindFirst(ClaimTypes.Email)?.Value
				?? ci.FindFirst("email")?.Value
				?? ci.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			if (string.IsNullOrEmpty(authorId))
				return Unauthorized();

            // === samo verifikovani autori smiju kreirati diskusiju ===
            var user = await userRepository.GetByEmailAsync(authorId);
            if (user == null || !user.IsAuthor)
                return Content(System.Net.HttpStatusCode.BadRequest,
                    new { message = "Samo verifikovani autori mogu da kreiraju diskusiju." });

            var req = HttpContext.Current.Request;
			var dto = new CreateDiscussionDTO
			{
				MovieId = req.Form["movieId"]  // id filma kojeg je kliknuo na frontu
			};

			var result = await discussionService.CreateDiscussionAsync(dto, authorId);

			return result.Success
				? (IHttpActionResult)Ok("Discussion created.")
				: Content(HttpStatusCode.BadRequest, result);
		}
		#endregion


		#region Kreiranje diskusije o novom filmu
		//ovo je ukoliko korisnik pravi diskusiju o novom filmu koji nije u tabeli
		[HttpPost]
		[Route("api/discussions/create-with-movie")]
		public async Task<IHttpActionResult> CreateWithMovie()
		{
			var ci = (ClaimsIdentity)User.Identity;
			var authorId =
				ci.FindFirst(ClaimTypes.Email)?.Value
				?? ci.FindFirst("email")?.Value
				?? ci.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			if (string.IsNullOrEmpty(authorId))
				return Unauthorized();

            // === samo verifikovani autori smiju kreirati diskusiju ===
            var user = await userRepository.GetByEmailAsync(authorId);
            if (user == null || !user.IsAuthor)
                return Content(System.Net.HttpStatusCode.BadRequest,
                    new { message = "Samo verifikovani autori mogu da kreiraju diskusiju." });

            var req = HttpContext.Current.Request;
			var dto = new CreateDiscussionWithMovieDTO
			{
				Title = req.Form["title"],
				Year = req.Form["year"],
				Genre = req.Form["genre"],
				IMDBGrade = req.Form["imdbGrade"] ?? req.Form["IMDBGrade"],
				Synopsis = req.Form["synopsis"],
				Duration = req.Form["duration"],
				MovieImageUrl = req.Files["movieImageUrl"],
			};

			var result = await discussionService.CreateDiscussionWithNewMovieAsync(dto, authorId);

			return result.Success
				? (IHttpActionResult)Ok("Discussion created.")
				: Content(System.Net.HttpStatusCode.BadRequest, result);
		}
		#endregion


		#region Funkcija za pozitivne i negativne glasove
		//funkcija za pozitivne i negativne glasove(id je id diskusije)
		[HttpPost]
		[Route("api/discussions/{id}/vote")]
		[Authorize]
		public async Task<IHttpActionResult> Vote(string id, [FromUri] bool isPositive)
		{
			var ci = (ClaimsIdentity)User.Identity;
			var voterId =
				ci.FindFirst(ClaimTypes.Email)?.Value
				?? ci.FindFirst("email")?.Value
				?? ci.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			if (string.IsNullOrEmpty(voterId))
				return Unauthorized();

			var result = await discussionService.ReactToDiscussionAsync(id, isPositive, voterId);

			return result.Success
				? (IHttpActionResult)Ok("Vote recorded.")
				: Content(HttpStatusCode.BadRequest, result);
		}
		#endregion


		#region Funkcija za pracenje diskusije od strane korisnika koji nije njen kreator
		[HttpPost]
		[Route("api/discussions/{id}/follow")]
		[Authorize]
		public async Task<IHttpActionResult> Follow(string id)
		{
			var ci = (ClaimsIdentity)User.Identity;
			var userId =
				ci.FindFirst(ClaimTypes.Email)?.Value
				?? ci.FindFirst("email")?.Value
				?? ci.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			if (string.IsNullOrEmpty(userId)) return Unauthorized();

			var userEmail = ci.FindFirst(ClaimTypes.Email)?.Value ?? userId;

			var result = await discussionService.FollowDiscussionAsync(id, userId, userEmail);
			return result.Success ? (IHttpActionResult)Ok("Discussion created.")
				: Content(System.Net.HttpStatusCode.BadRequest, result);
		}
		#endregion


		#region Funkcija za otpracivanje diskusije od strane korisnika koji nije njen kreator
		[HttpDelete]
		[Route("api/discussions/{id}/unfollow")]
		[Authorize]
		public async Task<IHttpActionResult> Unfollow(string id)
		{
			var ci = (ClaimsIdentity)User.Identity;
			var userId =
				ci.FindFirst(ClaimTypes.Email)?.Value
				?? ci.FindFirst("email")?.Value
				?? ci.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			if (string.IsNullOrEmpty(userId)) return Unauthorized();

			var result = await discussionService.UnfollowDiscussionAsync(id, userId);
			return result.Success ? (IHttpActionResult)Ok("Discussion created.")
				: Content(System.Net.HttpStatusCode.BadRequest, result);
		}
		#endregion


		#region Funkcija za pretragu po naslovu i zanru filma
		[HttpGet]
		[Route("api/discussions/search")]
		public async Task<IHttpActionResult> Search([FromUri] string title = null, [FromUri] string genre = null)
		{
			if (string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(genre))
				return Content(HttpStatusCode.BadRequest, new { message = "Provide title or genre." });

			var list = await discussionService.SearchDiscussionsByMovieAsync(title, genre);
			return Ok(list); // ili mapiraj na svoj DTO ako želiš
		}
		#endregion


		#region Funkcija za dobavljanje diskusija po filmu
		// GET /api/movies/{movieId}/discussions — direktno po filmu
		[HttpGet]
		[Route("api/movies/{movieId}/discussions")]
		public async Task<IHttpActionResult> GetByMovie(string movieId)
		{
			var list = await discussionService.GetDiscussionsForMovieAsync(movieId);
			return Ok(list);
		}
		#endregion


		#region Funkcija za sortiranje diskusije na osnovu POZITIVNIH glasova
		[HttpGet]
		[Route("api/discussions/most-positive")]
		public async Task<IHttpActionResult> Top([FromUri] int? take = null)
		{
			var list = await discussionService.GetDiscussionsSortedByPositiveAsync(take);
			return Ok(list);
		}
		#endregion

		#region Funkcija za sortiranje diskusije na osnovu NEGATIVNIH glasova
		[HttpGet]
		[Route("api/discussions/most-negative")]
		public async Task<IHttpActionResult> MostNegative([FromUri] int? take = null)
		{
			var list = await discussionService.GetDiscussionsSortedByNegativeAsync(take);
			return Ok(list);
		}
        #endregion

        #region Get discussion details by ID
        [HttpGet]
        [Route("api/discussions/{id}")]
        public async Task<IHttpActionResult> GetDiscussionById(string id)
        {
            var discussion = await discussionService.GetDiscussionDetailsAsync(id);

            if (discussion == null)
                return NotFound();

            return Ok(discussion);
            // očekuj DTO: { id, title, year, genre, imdbGrade, synopsis, duration, imageUrl }
        }
        #endregion

        #region Get Discussion by Movie
        [HttpGet]
        [Route("api/discussions/by-movie/{movieId}")]
        public async Task<IHttpActionResult> GetDiscussionByMovieId(string movieId)
        {
            var discussion = await discussionService.GetByMovieIdAsync(movieId);
            if (discussion == null) return NotFound();
            return Ok(discussion); // { id = discussion.RowKey }
        }
        #endregion

        #region Delete discussion (only allowed for its author)
        [HttpDelete]
        [Route("api/discussions/{id}")]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var ci = (ClaimsIdentity)User.Identity;
            var currentUserEmail = ci.FindFirst(ClaimTypes.Email)?.Value
                                   ?? ci.FindFirst("email")?.Value;

            var currentUserId = ci.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? ci.FindFirst("sub")?.Value;

            if (string.IsNullOrWhiteSpace(currentUserEmail))
                return Unauthorized();

            // 2) Pokušaćemo da obrišemo i film povezan sa diskusijom
            try
            {
                // Dobavi diskusiju (pre nego što je obrišeš)
                var discussionDetails = await discussionService.GetDiscussionDetailsAsync(id);

                if (discussionDetails != null && !string.IsNullOrEmpty(discussionDetails.MovieId))
                {
                    var movieDeleteResult = await movieService.DeleteMovieByIdAsync(discussionDetails.MovieId);

                    if (!movieDeleteResult.Success)
                    {
                        // opcionalno: loguj, ali ne prekidaj operaciju
                    }
                }
            }
            catch
            {
                // opcionalno: log grešku, ali ne prekidaj brisanje diskusije
            }

            var result = await discussionService.DeleteDiscussionAsync(id, currentUserEmail);

            if (!result.Success)
                return Content(System.Net.HttpStatusCode.BadRequest, result);

            return result.Success
                ? (IHttpActionResult)Ok("Discussion deleted.")
                : Content(System.Net.HttpStatusCode.BadRequest, result);
        }
        #endregion


        #region Update discussion (you should pass discussion id) - it is only allowed for its author
        [Authorize]
        [HttpPut]
        [Route("api/discussions/{id}/update-movie")]
        public async Task<IHttpActionResult> UpdateMovieFromDiscussion(string id)
        {
            var ci = (ClaimsIdentity)User.Identity;
            var currentUserEmail = ci.FindFirst(ClaimTypes.Email)?.Value
                                   ?? ci.FindFirst("email")?.Value;
            if (string.IsNullOrWhiteSpace(currentUserEmail))
                return Unauthorized();

            var req = HttpContext.Current.Request;
            var dto = new UpdateMovieDTO
            {
                Title = req.Form["title"],
                Year = req.Form["year"],
                Genre = req.Form["genre"],
                IMDBGrade = req.Form["imdbGrade"] ?? req.Form["IMDBGrade"],
                Synopsis = req.Form["synopsis"],
                Duration = req.Form["duration"],
                MovieImageUrl = req.Files["movieImageUrl"] // opcionalno
            };

            var result = await discussionService.UpdateMovieViaDiscussionAsync(id, dto, currentUserEmail);

            return result.Success
                ? (IHttpActionResult)Ok("Discussion movie updated.")
                : Content(System.Net.HttpStatusCode.BadRequest, result);
        }
        #endregion

        #region voteDiscussion
        [HttpPost]
        [Route("api/discussions/extended/{discussionId}/vote")]
        public async Task<IHttpActionResult> VoteDiscussion(string discussionId, bool isPositive)
        {
            var ci = (ClaimsIdentity)User.Identity;
            string currentUserId =
                ci.FindFirst(ClaimTypes.Email)?.Value
                ?? ci.FindFirst("email")?.Value
                ?? ci.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var updatedDiscussion = await discussionService.VoteDiscussionAsync(discussionId, currentUserId, isPositive);
            return Ok(updatedDiscussion); // vraća DTO sa novim brojevima
        }
        #endregion
    }
}