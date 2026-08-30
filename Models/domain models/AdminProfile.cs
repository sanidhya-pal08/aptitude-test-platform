namespace Aptitude_test.Models.domain_models
{
    public class AdminProfile
    {
        public Guid UserId { get; set; } // PK + FK (logical only — User lives in Auth DB)

        public ICollection<AdminActivityLogEntry> ActivityLog { get; set; } = new List<AdminActivityLogEntry>();
    }
}