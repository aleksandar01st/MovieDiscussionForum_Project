using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MovieDiscussionServiceRole.DTO
{
	public class ValidationResponseDTO
	{
		public bool Success { get; set; } = false;
		public List<FieldError> Errors { get; set; } = new List<FieldError>();
        public string CommentId { get; set; }
    }

	public class FieldError
	{
		public string Field { get; set; }
		public string Message { get; set; }
	}
}