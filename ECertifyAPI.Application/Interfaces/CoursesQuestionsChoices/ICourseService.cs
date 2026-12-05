using ECertifyAPI.Application.DTOs;

namespace ECertifyAPI.Application.Interfaces.CoursesQuestionsChoices
{
    public interface ICourseService
    {
        Task<IEnumerable<CourseDTO>> GetAllCoursesAsync();
        Task<CourseDTO?> GetCourseByIdAsync(Guid courseId);
        Task AddCourseAsync(CreateCourseDTO course);
        Task UpdateCourseAsync(Guid courseId, UpdateCourseDTO course);
        Task DeleteCourseAsync(Guid courseId);
        Task UpdateDescriptionAsync(Guid courseId, string description);

    }
}
