using Antlr.Runtime.Tree;
using MovieDiscussionServiceRole.AzureStorage;
using MovieDiscussionServiceRole.DTO;
using MovieDiscussionServiceRole.Entities;
using MovieDiscussionServiceRole.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace MovieDiscussionServiceRole.Services
{
    public class CommentService
    {
		private readonly CommentRepository commentRepository;
		private readonly DiscussionRepository discussionRepository;
		private readonly UserRepository userRepository;

		public CommentService(CommentRepository commentRepo, DiscussionRepository discussionRepo, UserRepository userRepo)
		{
			commentRepository = commentRepo;
			discussionRepository = discussionRepo;
			userRepository = userRepo;
		}

		#region Add comment to discussion
		public async Task<ValidationResponseDTO> AddCommentAsync(string discussionId, string userId, string text)
		{
			var errors = new List<FieldError>();

			if (string.IsNullOrWhiteSpace(text))
			{
				errors.Add(new FieldError { Field = "text", Message = "Comment text is required." });
				return new ValidationResponseDTO { Success = false, Errors = errors };
			}

			// Učitavanje diskusije i zabrana autoru da komentariše
			var d = await discussionRepository.GetByIdAsync(discussionId);
			if (d == null)
			{
				errors.Add(new FieldError { Field = "discussionId", Message = "Discussion not found." });
				return new ValidationResponseDTO { Success = false, Errors = errors };
			}
			if (!string.IsNullOrEmpty(d.AuthorId) &&
				string.Equals(d.AuthorId, userId, StringComparison.OrdinalIgnoreCase))
			{
				errors.Add(new FieldError { Field = "auth", Message = "Author cannot comment on their own discussion." });
				return new ValidationResponseDTO { Success = false, Errors = errors };
			}

            var user = await userRepository.GetByEmailAsync(userId); // ili GetByEmailAsync(userId)
            var userName = user?.Name ?? userId;

            //  Upis komentara
            var comment = new Comment
			{
				CommentId = Guid.NewGuid().ToString("N"),
				DiscussionId = discussionId,
				UserId = userId,
                UserName = userName,
                Text = text,
				CreatedAt = DateTime.UtcNow
			};
			await commentRepository.CreateCommentAsync(comment);

			// uvecati broj komentara CommentsCount (ETag retry)
			for (int attempt = 0; attempt < 5; attempt++)
			{
				var fresh = await discussionRepository.GetByIdAsync(discussionId);
				if (fresh == null)
				{
					break;
				}

				fresh.CommentsCount += 1;

				if (await discussionRepository.TryReplaceAsync(fresh))
				{
					return new ValidationResponseDTO { Success = true, Errors = new List<FieldError>(), CommentId = comment.CommentId };
				}

				await Task.Delay(20 * (attempt + 1));
			}

			return new ValidationResponseDTO
			{
				Success = true,
				Errors = new List<FieldError>(),
                CommentId = comment.CommentId
            };
		}
		#endregion


		public async Task<List<CommentTableEntity>> GetCommentsAsync(string discussionId)
		{
			return await commentRepository.GetCommentsForDiscussionAsync(discussionId);
		}


	}
}