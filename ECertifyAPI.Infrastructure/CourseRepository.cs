using ECertifyAPI.Application.Interfaces.CoursesQuestionsChoices;
using ECertifyAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.NativeInterop;

namespace ECertifyAPI.Infrastructure
{
    public class CourseRepository : ICourseRepository
    {
        private readonly ECertifyContext _context;
        public CourseRepository(ECertifyContext context)
        {
            _context = context;
        }

        public async Task AddCourseAsync(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCourseAsync(Course course)
        {
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Course>> GetAllCoursesAsync()
        {
            return await  _context.Courses.ToListAsync();            
        }

        public async Task<Course?> GetCourseByIdAsync(Guid courseId)
        {
           return await  _context.Courses.FindAsync(courseId);           
        }

        public async Task<bool> IsTitleDuplicateAsync(string title, Guid? courseId = null)
        {
            return courseId.HasValue ? await _context.Courses.AnyAsync(course => course.Title.ToLower() == title.ToLower() && course.CourseId != courseId ) : //update case
           await _context.Courses.AnyAsync(course => course.Title.ToLower() == title.ToLower()); //insert case
        }

        public async Task UpdateCourseAsync(Course course)
        {
           _context.Courses.Update(course);
           await _context.SaveChangesAsync();
        }

        public async Task UpdateDescriptionAsync(Guid courseId, string description)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null) throw new KeyNotFoundException($"Course not found.");

            course.Description = description;
            await _context.SaveChangesAsync();
        }
    }
}
