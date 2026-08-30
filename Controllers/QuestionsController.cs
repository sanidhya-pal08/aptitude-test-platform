using Aptitude_test.Data;
using Aptitude_test.Models.domain_models;
using Aptitude_test.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aptitude_test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionsController : ControllerBase
    {
        private readonly AptitudeTestDbContext dbContext;

        public QuestionsController(AptitudeTestDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        // GET: api/Questions
        [HttpGet]
        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> GetAll()
        {
            var questions = await dbContext.Questions
                .Include(q => q.Options)
                .ToListAsync();

            return Ok(questions.Select(MapToDto));
        }

        // GET: api/Questions/{id}
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var question = await dbContext.Questions
                .Include(q => q.Options)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question == null)
                return NotFound();

            return Ok(MapToDto(question));
        }

        // POST: api/Questions
        [HttpPost]
        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> Create([FromBody] QuestionCreateDto request)
        {
            if (request.Options.Count < 2)
                return BadRequest("A question needs at least 2 options.");

            if (request.CorrectOptionIndex < 0 || request.CorrectOptionIndex >= request.Options.Count)
                return BadRequest("CorrectOptionIndex is out of range.");

            var question = new Question
            {
                Id = Guid.NewGuid(),
                Category = request.Category,
                SubTopic = request.SubTopic,
                Difficulty = (Difficulty)request.Difficulty,
                QuestionText = request.QuestionText,
                ImageUrl = request.ImageUrl,
                Explanation = request.Explanation,
                Status = QuestionStatus.Active
            };

            for (int i = 0; i < request.Options.Count; i++)
            {
                question.Options.Add(new QuestionOption
                {
                    Id = Guid.NewGuid(),
                    OptionText = request.Options[i],
                    DisplayOrder = i
                });
            }

            question.CorrectAnswerId = question.Options.ElementAt(request.CorrectOptionIndex).Id;

            dbContext.Questions.Add(question);
            await dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = question.Id }, MapToDto(question));
        }

        // PUT: api/Questions/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> Update(Guid id, [FromBody] QuestionCreateDto request)
        {
            var question = await dbContext.Questions
                .Include(q => q.Options)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question == null)
                return NotFound();

            if (request.Options.Count < 2)
                return BadRequest("A question needs at least 2 options.");

            question.Category = request.Category;
            question.SubTopic = request.SubTopic;
            question.Difficulty = (Difficulty)request.Difficulty;
            question.QuestionText = request.QuestionText;
            question.ImageUrl = request.ImageUrl;
            question.Explanation = request.Explanation;

            dbContext.QuestionOptions.RemoveRange(question.Options);
            question.Options.Clear();

            for (int i = 0; i < request.Options.Count; i++)
            {
                question.Options.Add(new QuestionOption
                {
                    Id = Guid.NewGuid(),
                    OptionText = request.Options[i],
                    DisplayOrder = i
                });
            }

            if (request.CorrectOptionIndex < 0 || request.CorrectOptionIndex >= request.Options.Count)
                return BadRequest("CorrectOptionIndex is out of range.");

            question.CorrectAnswerId = question.Options.ElementAt(request.CorrectOptionIndex).Id;

            await dbContext.SaveChangesAsync();

            return Ok(MapToDto(question));
        }

        // DELETE: api/Questions/{id} — soft delete
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var question = await dbContext.Questions.FindAsync(id);
            if (question == null)
                return NotFound();

            question.Status = QuestionStatus.Deleted;
            await dbContext.SaveChangesAsync();

            return NoContent();
        }

        private static QuestionResponseDto MapToDto(Question q) => new()
        {
            Id = q.Id,
            Category = q.Category,
            SubTopic = q.SubTopic,
            Difficulty = q.Difficulty.ToString(),
            QuestionText = q.QuestionText,
            ImageUrl = q.ImageUrl,
            Options = q.Options.Select(o => new QuestionOptionDto
            {
                Id = o.Id,
                OptionText = o.OptionText,
                DisplayOrder = o.DisplayOrder
            }).OrderBy(o => o.DisplayOrder).ToList(),
            CorrectAnswerId = q.CorrectAnswerId,
            Explanation = q.Explanation,
            Status = q.Status.ToString()
        };
    }
}