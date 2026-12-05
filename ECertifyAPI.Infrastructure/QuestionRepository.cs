using AutoMapper;
using ECertifyAPI.Application.DTOs;
using ECertifyAPI.Application.Interfaces.CoursesQuestionsChoices;
using ECertifyAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECertifyAPI.Infrastructure
{

    public class QuestionRepository : IQuestionRepository
    {
        private readonly ECertifyContext _context;
        private readonly IMapper mapper;

        public QuestionRepository(ECertifyContext context, IMapper mapper)
        {
            _context = context;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<Question>> GetAllQuestionsAsync()
        {
            return await _context.Questions.Include(q => q.Choices).ToListAsync();
        }

        public async Task<Question?> GetQuestionByIdAsync(Guid id)
        {
            return await _context.Questions.Include(q => q.Choices).FirstOrDefaultAsync(q => q.QuestionId == id);
        }

        public async Task<Question> AddQuestionAsync(Question question)
        {
            await _context.Questions.AddAsync(question);
            await _context.SaveChangesAsync();
            return question;
        }

        public async Task UpdateQuestionAsync(Question question)
        {
            _context.Questions.Update(question);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsQuestionDuplicateAsync(Guid CourseId, string questionText, Guid? questionId = null)
        {
            return questionId.HasValue?  await _context.Questions.AnyAsync(q => q.CourseId == CourseId && q.QuestionText.ToLower() == questionText.ToLower() && q.QuestionId != questionId) : //update case
                await _context.Questions.AnyAsync(q => q.CourseId == CourseId && q.QuestionText.ToLower() == questionText.ToLower()); //insert case
        }

        public async Task DeleteQuestionAsync(Question question)
        {
            //currently case delete not enable hence we use like this, if we enable case deleteing in table
            // Remove all choices associated with the question
            var choices = _context.Choices.Where(c => c.QuestionId == question.QuestionId);
            _context.Choices.RemoveRange(choices);

            // Now remove the question
            _context.Questions.Remove(question);

            await _context.SaveChangesAsync();
        }

        public async Task UpdateQuestionAndChoicesAsync(Guid questionId, QuestionDTO dto)
        {
            var question = await GetQuestionByIdAsync(questionId);
            if (question == null)
                throw new KeyNotFoundException("Question not found");

            mapper.Map(dto, question);
            _context.ChangeTracker.DetectChanges();
            // Find choices to delete
            var incomingChoiceIds = dto.Choices
                .Where(c => c.ChoiceId != Guid.Empty)
                .Select(c => c.ChoiceId)
                .ToList();

            var choicesToDelete = question.Choices
                .Where(c => !incomingChoiceIds.Contains(c.ChoiceId))
                .ToList();

            _context.Choices.RemoveRange(choicesToDelete);

            // Update or add choices
            foreach (var choiceDto in dto.Choices)
            {
                var existingChoice = question.Choices
                    .FirstOrDefault(c => c.ChoiceId == choiceDto.ChoiceId
                                         && choiceDto.ChoiceId != Guid.Empty);

                if (existingChoice != null)
                {
                    mapper.Map(choiceDto, existingChoice);
                }
                else
                {
                    var newChoice = mapper.Map<Choice>(choiceDto);
                    newChoice.QuestionId = question.QuestionId;
                    question.Choices.Add(newChoice);
                }
            }

            await UpdateQuestionAsync(question);
        }
    }
}
