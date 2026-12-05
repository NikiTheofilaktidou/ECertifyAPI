using AutoMapper;
using ECertifyAPI.Application.DTOs;
using ECertifyAPI.Application.Interfaces.CoursesQuestionsChoices;
using ECertifyAPI.Domain.Entities;

namespace ECertifyAPI.Application.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IMapper _mapper;

        public CourseService(ICourseRepository courseRepository, IMapper mapper)
        {
            this._courseRepository = courseRepository;
            this._mapper = mapper;
        }
        public async Task AddCourseAsync(CreateCourseDTO createCourseDTO)
        {
            var course = _mapper.Map<Course>(createCourseDTO);
            course.CreatedBy = Guid.Parse("3AED7935-94BB-F111-B989-C4D0E398F278");
            course.CreatedOn = DateTime.Now;
            await _courseRepository.AddCourseAsync(course);
        }

        public async Task DeleteCourseAsync(Guid courseId)
        {
           var course = await _courseRepository.GetCourseByIdAsync(courseId);
            if (course == null) throw new KeyNotFoundException($"Course not found.");

            await _courseRepository.DeleteCourseAsync(course);
        }

        public async Task<IEnumerable<CourseDTO>> GetAllCoursesAsync()
        {
           var courses = await _courseRepository.GetAllCoursesAsync();
            return _mapper.Map<IEnumerable<CourseDTO>>(courses);            
        }

        public async Task<CourseDTO?> GetCourseByIdAsync(Guid courseId)
        {
            var course = await _courseRepository.GetCourseByIdAsync(courseId);
            return _mapper.Map<CourseDTO?>(course);
        }

        public async Task UpdateCourseAsync(Guid courseId, UpdateCourseDTO updateCourseDTO)
        {
            var course = await _courseRepository.GetCourseByIdAsync(courseId);
            if (course == null) throw new KeyNotFoundException($"Course not found.");

            _mapper.Map(updateCourseDTO, course);
            await _courseRepository.UpdateCourseAsync(course);
        }

        public async Task UpdateDescriptionAsync(Guid courseId, string description)
        {
           await _courseRepository.UpdateDescriptionAsync(courseId, description);
        }   
    }
}
