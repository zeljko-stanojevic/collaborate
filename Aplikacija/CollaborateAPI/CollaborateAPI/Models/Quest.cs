using System.Collections.Generic;

namespace CollaborateAPI.Models
{
    public class Quest
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
        public bool HasSubtasks { get; set; }
        public System.DateTime DateCreated { get; set; }
        public List<Quest> Children { get; set; }

        public Quest()
        {
            Children = new List<Quest>();
        }

    }
}
