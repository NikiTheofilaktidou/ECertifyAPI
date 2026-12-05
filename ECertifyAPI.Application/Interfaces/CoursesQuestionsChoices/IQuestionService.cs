using ECertifyAPI.Application.DTOs;

namespace ECertifyAPI.Application.Interfaces.CoursesQuestionsChoices
{
    public interface IQuestionService
    {
        Task<IEnumerable<QuestionDTO>> GetAllQuestionsAsync();
        Task<QuestionDTO?> GetQuestionByIdAsync(Guid id);
        Task AddQuestionAsync(CreateQuestionDTO dto);
        Task UpdateQuestionAsync(Guid id, UpdateQuestionDTO dto);
        Task DeleteQuestionAsync(Guid id);
        Task<QuestionDTO> AddQuestionAndChoicesAsync(QuestionDTO dto);
        Task UpdateQuestionAndChoicesAsync(Guid id, QuestionDTO dto);
    }
}
