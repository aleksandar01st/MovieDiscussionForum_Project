using Microsoft.WindowsAzure.Storage.Table;
using MovieDiscussionServiceRole.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace MovieDiscussionServiceRole.AzureStorage
{
    public class UserTableEntity : TableEntity
    {

        public UserTableEntity() { }

        public UserTableEntity(User user)
        {
            PartitionKey = "User";
            RowKey = Guid.NewGuid().ToString();
            Name = user.Name;
            LastName = user.LastName;
            Gender = user.Gender;
            Country = user.Country;
            City = user.City;
            Address = user.Address;
            IsAuthor = user.IsAuthor;
            Email = user.Email;
            Password = user.Password;
            ProfilePictureUrl = user.ProfilePictureUrl;
        }

        public string Name { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public bool IsAuthor { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ProfilePictureUrl { get; set; }
    }
}