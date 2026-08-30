namespace Aptitude_test.Models.domain_models
{
    public class AdminActivityLogEntry
    {
        public Guid Id { get; set; }
        public Guid AdminProfileUserId { get; set; }
        public string Action { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
