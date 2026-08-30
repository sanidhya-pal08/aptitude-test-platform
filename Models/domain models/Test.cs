namespace Aptitude_test.Models.domain_models
{
    public class Test
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; } // owning candidate
        public CandidateProfile Owner { get; set; }
        public int NumberOfQuestions { get; set; }
        public TimeSpan? ElapsedTime { get; set; }
        public decimal? PercentageScore { get; set; }
        public int? OverallScore { get; set; }
        public TestStatus Status { get; set; } // enum: Incomplete, Completed
        public bool NegativeMarkingEnabled { get; set; }

        public ICollection<TestQuestion> AssignedQuestions { get; set; } = new List<TestQuestion>();
    }

    public enum TestStatus { Incomplete, Completed }

}
