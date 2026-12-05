using ECertifyAPI.Domain.Entities;

namespace ECertifyAPI.Application.Interfaces.CoursesQuestionsChoices
{
    public interface ICourseRepository
    {
        Task<IEnumerable<Course>> GetAllCoursesAsync();
        Task<Course?> GetCourseByIdAsync(Guid courseId);
        Task<bool> IsTitleDuplicateAsync(string title, Guid? courseId =  null);
        Task AddCourseAsync(Course course);
        Task UpdateCourseAsync(Course course);
        Task DeleteCourseAsync(Course course);
        Task UpdateDescriptionAsync(Guid courseId, string description);
    }
}
