using MovieDiscussionServiceRole.AzureStorage;
using MovieDiscussionServiceRole.DTO;
using MovieDiscussionServiceRole.Message;
using MovieDiscussionServiceRole.Repositories;
using MovieDiscussionServiceRole.Services;
using System;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace MovieDiscussionServiceRole.Controllers
{
    public class CommentController : ApiController
    {
        private readonly CommentService commentService;
        private readonly UserRepository userRepository;

        public class CommentNotificationMessage
        {
            public string CommentId { get; set; }
            public string DiscussionId { get; set; }
        }

        public CommentController()
        {
            var commentRepo = new CommentRepository();
            var discussionRepo = new DiscussionRepository();
            var userRepo = new UserRepository();
            commentService = new CommentService(commentRepo, discussionRepo, userRepo);
            userRepository = new UserRepository();
        }

        #region Add Comment
        [HttpPost]
        [Route("api/discussions/{discussionId}/comments")]
        public async Task<IHttpActionResult> Add(string discussionId)
        {
            var ci = (ClaimsIdentity)User.Identity;
            var userId =
                ci.FindFirst(ClaimTypes.Email)?.Value
                ?? ci.FindFirst("email")?.Value
                ?? ci.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var text = HttpContext.Current.Request.Form["text"];

            var result = await commentService.AddCommentAsync(discussionId, userId, text);

            if (!result.Success)
                return Content(HttpStatusCode.BadRequest, result);

            var user = await userRepository.GetByEmailAsync(userId);

            var commentDto = new CommentDto
            {
                CommentId = result.CommentId,
                DiscussionId = discussionId,
                Text = text,
                UserId = userId,
                UserName = user?.Name ?? userId.Split('@')[0],
                CreatedAt = DateTime.UtcNow
            };

            await QueueFactory.EnqueueCommentAsync(
                Microsoft.Azure.CloudConfigurationManager.GetSetting("DataConnectionString"),
                "notifications",
                new CommentNotificationMessage
                {
                    CommentId = result.CommentId,
                    DiscussionId = discussionId
                }
            );

            return Ok(commentDto);
        }
        #endregion

        #region Get Comments
        [HttpGet]
        [Route("api/discussions/{discussionId}/comments")]
        public async Task<IHttpActionResult> Get(string discussionId)
        {
            var list = await commentService.GetCommentsAsync(discussionId);

            // mapiraj CommentTableEntity -> CommentDto
            var dtos = list.Select(c => new CommentDto
            {
                CommentId = c.RowKey,
                DiscussionId = discussionId,
                Text = c.Text,
                UserId = c.UserId,
                UserName = c.UserName, // kasnije možeš dohvatiti pravo ime iz UserRepository
                CreatedAt = c.CreatedAt
            }).ToList();

            return Ok(dtos);
        }
        #endregion
    }
}
