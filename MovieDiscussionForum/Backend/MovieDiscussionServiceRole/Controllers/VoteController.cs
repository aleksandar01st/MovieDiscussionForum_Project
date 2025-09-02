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
using System.Web.Mvc;

namespace MovieDiscussionServiceRole.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class VoteController : ApiController
    {
        private readonly DiscussionService discussionService;

        public VoteController()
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
        [System.Web.Http.Route("api/vote/{discussionId}")]
        public async Task<IHttpActionResult> GetVotes(string discussionId)
        {
            var ci = (ClaimsIdentity)User.Identity;
            string currentUserId =
                ci.FindFirst(ClaimTypes.Email)?.Value
                ?? ci.FindFirst("email")?.Value
                ?? ci.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var discussion = await discussionService.GetDiscussionDetailsForUserAsync(discussionId, currentUserId);
            if (discussion == null) return NotFound();

            return Ok(discussion); // vraća DTO sa PositiveVotesCount, NegativeVotesCount, UserVote
        }

        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("api/vote/{discussionId}")]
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

    }
}