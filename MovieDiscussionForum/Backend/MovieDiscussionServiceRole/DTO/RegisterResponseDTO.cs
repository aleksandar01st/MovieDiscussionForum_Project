using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MovieDiscussionServiceRole.DTO
{
    public class RegisterResponseDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string ProfilePictureUrl { get; set; }
    }
}