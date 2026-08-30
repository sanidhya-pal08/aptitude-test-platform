using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Aptitude_test.Models.domain_models;

namespace Aptitude_test.Data
{
    public class AptitudeTestAuthDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
    {
        public AptitudeTestAuthDbContext(DbContextOptions<AptitudeTestAuthDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }
}