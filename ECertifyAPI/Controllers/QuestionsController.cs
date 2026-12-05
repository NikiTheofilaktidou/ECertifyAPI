using ECertifyAPI.Application.DTOs;
using ECertifyAPI.Application.Interfaces.CoursesQuestionsChoices;
using ECertifyAPI.Validation;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ECertifyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionsController : ControllerBase
    {
        private readonly IQuestionService _service;
        private readonly ValidationHelper _validationHelper;
        public QuestionsController(IQuestionService service, ValidationHelper validationHelper)
        {
            _service = service;
            _validationHelper = validationHelper;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<QuestionDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<QuestionDTO>>> GetQuestions()
        {
            return Ok(await _service.GetAllQuestionsAsync());
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(QuestionDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<QuestionDTO>> GetQuestion(Guid id)        
        {
            var question = await _service.GetQuestionByIdAsync(id);
            return question == null ? NotFound() : Ok(question);
        }

        [HttpPost]
        [ProducesResponseType(typeof(CreateQuestionDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateQuestion([FromBody] CreateQuestionDTO dto)
        {
            var validationResult = await _validationHelper.ValidateQueryAsync(dto);
            if (!validationResult.IsValid) 
                return BadRequest(validationResult.Errors);

            await _service.AddQuestionAsync(dto);
            return CreatedAtAction(nameof(GetQuestion), new { id = dto.CourseId }, dto);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateQuestion(Guid id, [FromBody] UpdateQuestionDTO dto)
        {
            var validationResult = await _validationHelper.ValidateQueryAsync(dto, id);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            await _service.UpdateQuestionAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteQuestion(Guid id)
        {
            await _service.DeleteQuestionAsync(id);
            return NoContent();
        }

        [HttpPost("CreateQuestionChoices")]
        [ProducesResponseType(typeof(QuestionDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateQuestionChoices([FromBody] QuestionDTO dto) 
        {
            var validationResults = await _validationHelper.ValidateQuestionAndChoicesAsync(dto);
            if (validationResults.Any(r => !r.IsValid))
                return BadRequest(validationResults.Where(r => !r.IsValid).SelectMany(r => r.Errors));

            var createdResource = await _service.AddQuestionAndChoicesAsync(dto);
            return CreatedAtAction(nameof(GetQuestion), new { id = createdResource.QuestionId }, createdResource); //using the id we sent
        }

        [HttpPut("UpdateQuestionAndChoices/{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateQuestionAndChoices(Guid id, [FromBody] QuestionDTO dto)
        {
            // Validate question and choices
            var validationResults = await _validationHelper.ValidateQuestionAndChoicesAsync(dto, id);
            if (validationResults.Any(r => !r.IsValid))
                return BadRequest(validationResults.Where(r => !r.IsValid).SelectMany(r => r.Errors));

            await _service.UpdateQuestionAndChoicesAsync(id, dto);
            return NoContent();
        }
    }
}