namespace Aptitude_test.Models.domain_models
{
    public class CandidateProfile
    {
        public Guid UserId { get; set; } // PK + FK (logical only — User lives in Auth DB)

        public int Points { get; set; }
        public CandidateLevel Level { get; set; }
        public decimal Accuracy { get; set; }
        public ICollection<Test> Tests { get; set; } = new List<Test>();
        public ICollection<QuestionStatByCategory> QuestionStatsByCategory { get; set; } = new List<QuestionStatByCategory>();
    }

    public enum CandidateLevel { Beginner, Intermediate, Skilled, Advanced, Expert, Master, Grandmaster }
}