namespace CollaborateAPI.Models
{
    public class Project
    {
        public string Id { get; set; }
        public string ProjectName { get; set; }
        public string Description { get; set; }
        public bool IsArchived { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsPrivate { get; set; }
        public int MemberLimit { get; set; }
        public bool HasSubtasks { get; set; }
        public System.DateTime DateCreated { get; set; }

        public Project()
        {

        }
    }
}
