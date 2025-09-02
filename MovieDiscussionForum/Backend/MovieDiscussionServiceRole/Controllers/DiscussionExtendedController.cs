using MovieDiscussionServiceRole.Repositories;
using MovieDiscussionServiceRole.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Cors;

namespace MovieDiscussionServiceRole.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class DiscussionExtendedController : ApiController
    {
        private readonly DiscussionService discussionService;

        public DiscussionExtendedController()
        {
            var discussionRepo = new DiscussionRepository();
            var movieRepo = new MovieRepository();
            var blobRepo = new MoviePictureBlobRepository();
            var voteRepo = new VoteRepository();
            var followerRepo = new FollowerRepository();
            var commentRepo = new CommentRepository();
            discussionService = new DiscussionService(discussionRepo, movieRepo, blobRepo, voteRepo, followerRepo, commentRepo);
        }

        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("api/discussions/extended/with-user-state")]
        public async Task<IHttpActionResult> GetAllWithUserState()
        {
            string currentUserId = null;

            // Uzmi korisnički ID ako postoji
            var ci = (ClaimsIdentity)User.Identity;
            currentUserId =
                ci.FindFirst(ClaimTypes.Email)?.Value
                ?? ci.FindFirst("email")?.Value
                ?? ci.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            // Ako nije prijavljen, currentUserId ostaje null
            var result = await discussionService.GetAllDiscussionsWithUserStateAsync(currentUserId);

            return Ok(result);
        }
    }
}