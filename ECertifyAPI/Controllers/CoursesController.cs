using ECertifyAPI.Application.DTOs;
using ECertifyAPI.Application.Interfaces.CoursesQuestionsChoices;
using ECertifyAPI.Validation;
using Microsoft.AspNetCore.Mvc;

namespace ECertifyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _service;
        private readonly ValidationHelper _validationHelper;

        public CoursesController(ICourseService service, ValidationHelper validationHelper)
        {
            _service = service;
            _validationHelper = validationHelper;
        }

        /// <summary>
        ///  Retrieves all courses.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CourseDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllCoursesAsync()
        {
            var courses = await _service.GetAllCoursesAsync();
            return Ok(courses);
        }

        /// <summary>
        ///  Retrieves a course by its ID.
        /// </summary>
        /// <param name="id">The ID of the course to retrieve.</param>
        /// <returns></returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CourseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCourse(Guid id)
        {
            var course = await _service.GetCourseByIdAsync(id);
            return course == null ? NotFound() : Ok(course);
        }

        /// <summary>
        ///  Creates a new course.
        /// </summary>
        /// <param name="courseDto">The DTO containing the course information.</param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(CourseDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateCourse([FromBody] CreateCourseDTO courseDto)
        {
            var validationResult = await _validationHelper.ValidateQueryAsync(courseDto);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            await _service.AddCourseAsync(courseDto);
            return CreatedAtAction(nameof(GetCourse), new { id = courseDto.Title }, courseDto);
        }

        /// <summary>
        ///  Updates an existing course.
        /// </summary>
        /// <param name="id">The ID of the course to update.</param>
        /// <param name="courseDto">The DTO containing the updated course information.</param>
        /// <returns></returns>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateCourse(Guid id, [FromBody] UpdateCourseDTO courseDto)
        {
            var validationResult = await _validationHelper.ValidateQueryAsync(courseDto, id);

            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            await _service.UpdateCourseAsync(id, courseDto);
            return NoContent();  //204
        }

        /// <summary>
        ///  Deletes a course by its ID.
        /// </summary>
        /// <param name="id">The ID of the course to delete.</param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteCourse(Guid id)
        {
            await _service.DeleteCourseAsync(id);
            return NoContent();
        }

        /// <summary>
        ///  Updates the description of an existing course.
        /// </summary>
        /// <param name="id">The ID of the course to update.</param>
        /// <param name="model">The DTO containing the updated course description.</param>
        /// <returns></returns>
        [HttpPatch("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateDescription([FromRoute] Guid id, [FromBody] UpdateCourseDescriptionDTO updateCourseDescriptionDTO)
        {
            var validationResult = await _validationHelper.ValidateQueryAsync(updateCourseDescriptionDTO);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            await _service.UpdateDescriptionAsync(id, updateCourseDescriptionDTO.Description);
            return NoContent();
        }
    }
}
