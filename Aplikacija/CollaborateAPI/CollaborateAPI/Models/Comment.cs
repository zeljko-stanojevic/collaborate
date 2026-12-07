using System;

namespace CollaborateAPI.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public DateTime Timestamp { get; set; }

        public Comment()
        {

        }
    }
}
