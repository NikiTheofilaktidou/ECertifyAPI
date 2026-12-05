using ECertifyAPI.Application.DTOs;
using ECertifyAPI.Domain.Entities;

namespace ECertifyAPI.Application.Interfaces.CoursesQuestionsChoices
{
    public interface IQuestionRepository
    {
        Task<IEnumerable<Question>> GetAllQuestionsAsync();
        Task<Question?> GetQuestionByIdAsync(Guid id);
        Task<Question> AddQuestionAsync(Question question);
        Task UpdateQuestionAsync(Question question);
        Task DeleteQuestionAsync(Question question);
        Task UpdateQuestionAndChoicesAsync(Guid questionId, QuestionDTO dto);
        Task<bool> IsQuestionDuplicateAsync(Guid courseId, string questionText, Guid? questionId = null);
    }
}
