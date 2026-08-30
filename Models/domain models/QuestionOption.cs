namespace Aptitude_test.Models.domain_models
{
    public class QuestionOption
    {
        public Guid Id { get; set; }
        public Guid QuestionId { get; set; }
        public Question Question { get; set; }
        public string OptionText { get; set; }
        public int DisplayOrder { get; set; }
    }
}