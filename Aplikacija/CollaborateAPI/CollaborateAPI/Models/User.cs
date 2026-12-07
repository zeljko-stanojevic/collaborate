using System;
using System.Text.Json.Serialization;

namespace CollaborateAPI.Models
{
    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool IsArchived { get; set; }
        public DateTime CreationDate { get; set; }
        public string Description { get; set; }
        public bool IsPublic { get; set; }
        public bool IsRecommendable { get; set; }
        public string Role { get; set; }

        public User()
        {

        }
    }
}
