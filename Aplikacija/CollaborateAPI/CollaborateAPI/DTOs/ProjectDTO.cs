namespace CollaborateAPI.DTOs
{
    public class ProjectDTO
    {
        public string Id { get; set; }
        public string ProjectName { get; set; }
        public string Description { get; set; }
        public bool IsArchived { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsPrivate { get; set; }
        public int MemberLimit { get; set; }
        public int CurrentMembers { get; set; }
        public bool HasSubtasks { get; set; }
        public System.DateTime DateCreated { get; set; }
        public string Role { get; set; }
        public ProjectDTO()
        {

        }
    }
}
