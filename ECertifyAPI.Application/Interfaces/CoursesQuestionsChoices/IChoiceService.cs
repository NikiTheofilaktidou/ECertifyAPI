using ECertifyAPI.Application.DTOs;

namespace ECertifyAPI.Application.Interfaces.CoursesQuestionsChoices
{
    public interface IChoiceService
    {
        Task<IEnumerable<ChoiceDTO>> GetAllChoicesAsync(Guid questionId);
        Task<ChoiceDTO?> GetChoiceByIdAsync(Guid choiceId);
        Task AddChoiceAsync(CreateChoiceDTO dto);
        Task UpdateChoiceAsync(Guid choiceId, UpdateChoiceDTO dto);
        //Task UpdateUserChoiceAsync(Guid choiceId, UpdateUserChoiceDTO dto);
        Task DeleteChoiceAsync(Guid choiceId);
    }
}
