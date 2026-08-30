using Aptitude_test.Models.domain_models;

namespace Aptitude_test.Models
{
    public class TestQuestion
    {
        public Guid Id { get; set; }
        public Guid TestId { get; set; }
        public Test Test { get; set; }
        public Guid QuestionId { get; set; }
        public Question Question { get; set; }
        public int DisplayOrder { get; set; }
    }
}
