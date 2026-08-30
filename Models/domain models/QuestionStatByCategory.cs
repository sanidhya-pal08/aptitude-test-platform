namespace Aptitude_test.Models.domain_models
{
    public class QuestionStatByCategory
    {
        public Guid Id { get; set; }
        public Guid CandidateProfileUserId { get; set; }
        public string Category { get; set; }
        public Difficulty Difficulty { get; set; }
        public int Count { get; set; }
    }

}
