using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MovieDiscussionServiceRole.Entities
{
    public class User
    {
        public string UserId { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public bool IsAuthor { get; set; }
        public string Email {  get; set; }
        public string Password { get; set; }
        public string ProfilePictureUrl { get; set; }
        //movie


    }
}