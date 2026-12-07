namespace CollaborateAPI.DTOs
{
    public class IssueDTO
    {
        public string Id { get; set; }
        public string Subject { get; set; }
        public string Content { get; set; }
        public bool IsUrgent { get; set; }
        public string Source { get; set; }
        public System.DateTime Timestamp { get; set; }

    }
}
