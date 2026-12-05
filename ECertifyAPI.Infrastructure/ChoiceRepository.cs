using ECertifyAPI.Application.Interfaces.CoursesQuestionsChoices;
using ECertifyAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECertifyAPI.Infrastructure
{
    public class ChoiceRepository : IChoiceRepository
    {
        private readonly ECertifyContext _context;
        public ChoiceRepository(ECertifyContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Choice>> GetAllChoicesAsync(Guid questionId)
        {
            return await _context.Choices.Where(c => c.QuestionId == questionId).ToListAsync();
        }

        public async Task<Choice?> GetChoiceByIdAsync(Guid id)
        {
            return await _context.Choices.FirstOrDefaultAsync(c => c.ChoiceId == id);
        }

        public async Task AddChoiceAsync(Choice choice)
        {
            await _context.Choices.AddAsync(choice);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsChoiceDuplicateAsync(Guid questionId, string choiceText, Guid? choiceId = null)
        {
            var isDuplicate = false;

            if (choiceId.HasValue)
            {
                isDuplicate = await _context.Choices.AnyAsync(c => c.QuestionId == questionId && c.ChoiceText.ToLower() == choiceText.ToLower() && (c.ChoiceId != choiceId)); //update case
            }
            else
            {
                isDuplicate = await _context.Choices.AnyAsync(c => c.QuestionId == questionId && c.ChoiceText.ToLower() == choiceText.ToLower()); //insert case
            }
            return isDuplicate;
        }

        public async Task UpdateChoiceAsync(Choice choice)
        {
            _context.Choices.Update(choice);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteChoiceAsync(Choice choice)
        {
            _context.Choices.Remove(choice);
            await _context.SaveChangesAsync();
        }
    }
}
