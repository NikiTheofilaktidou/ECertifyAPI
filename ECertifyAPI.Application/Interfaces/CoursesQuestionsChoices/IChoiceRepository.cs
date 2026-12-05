using ECertifyAPI.Domain.Entities;

namespace ECertifyAPI.Application.Interfaces.CoursesQuestionsChoices
{
    public interface IChoiceRepository
    {
        Task<IEnumerable<Choice>> GetAllChoicesAsync(Guid questionId);
        Task<Choice?> GetChoiceByIdAsync(Guid id);
        Task AddChoiceAsync(Choice choice);
        Task UpdateChoiceAsync(Choice choice);
        Task DeleteChoiceAsync(Choice choice);
        Task<bool> IsChoiceDuplicateAsync(Guid questionId, string choiceText, Guid? choiceId = null);
    }
}
