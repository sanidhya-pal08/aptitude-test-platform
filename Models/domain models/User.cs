using Microsoft.AspNetCore.Identity;

namespace Aptitude_test.Models.domain_models
{
    public class User : IdentityUser<Guid>
    {
        public UserRole Role { get; set; }
    }

    public enum UserRole {Candidate, Admin, Moderator }
}