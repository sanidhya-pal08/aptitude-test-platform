using Aptitude_test.Models;
using Aptitude_test.Models.domain_models;
using Microsoft.EntityFrameworkCore;

namespace Aptitude_test.Data
{
    public class AptitudeTestDbContext : DbContext
    {
        public AptitudeTestDbContext(DbContextOptions<AptitudeTestDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<AdminProfile>().HasKey(a => a.UserId);
            builder.Entity<CandidateProfile>().HasKey(c => c.UserId);

            builder.Entity<Test>()
                .HasOne(t => t.Owner)
                .WithMany(c => c.Tests)
                .HasForeignKey(t => t.UserId)
                .HasPrincipalKey(c => c.UserId);

            builder.Entity<QuestionStatByCategory>()
                .HasOne<CandidateProfile>()
                .WithMany(c => c.QuestionStatsByCategory)
                .HasForeignKey(q => q.CandidateProfileUserId)
                .HasPrincipalKey(c => c.UserId);

            builder.Entity<AdminActivityLogEntry>()
                .HasOne<AdminProfile>()
                .WithMany(a => a.ActivityLog)
                .HasForeignKey(l => l.AdminProfileUserId)
                .HasPrincipalKey(a => a.UserId);

            builder.Entity<CandidateProfile>()
                .Property(c => c.Accuracy)
                .HasPrecision(5, 2);

            builder.Entity<Test>()
                .Property(t => t.PercentageScore)
                .HasPrecision(5, 2);

            base.OnModelCreating(builder);
        }

        public DbSet<CandidateProfile> CandidateProfiles { get; set; }
        public DbSet<AdminProfile> AdminProfiles { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<QuestionOption> QuestionOptions { get; set; }
        public DbSet<Test> Tests { get; set; }
        public DbSet<TestQuestion> TestQuestions { get; set; }
        public DbSet<QuestionStatByCategory> QuestionStatsByCategory { get; set; }
        public DbSet<AdminActivityLogEntry> AdminActivityLogEntries { get; set; }
    }
}