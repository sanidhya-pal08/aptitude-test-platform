namespace Aptitude_test.Models.domain_models
{
    public class Question
    {
        public Guid Id { get; set; }
        public string Category { get; set; }
        public string SubTopic { get; set; }
        public Difficulty Difficulty { get; set; }
        public string QuestionText { get; set; }
        public string? ImageUrl { get; set; }
        public Guid? CorrectAnswerId { get; set; } // FK to QuestionOption
        public string? Explanation { get; set; }
        public QuestionStatus Status { get; set; }

        public ICollection<QuestionOption> Options { get; set; } = new List<QuestionOption>();
    }

    public enum Difficulty { Easy, Medium, Hard }
    public enum QuestionStatus { Active, Archived, Deleted }
}
