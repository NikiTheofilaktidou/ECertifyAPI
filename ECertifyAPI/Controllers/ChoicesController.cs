using ECertifyAPI.Application.DTOs;
using ECertifyAPI.Application.Interfaces.CoursesQuestionsChoices;
using ECertifyAPI.Validation;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ECertifyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChoicesController : ControllerBase
    {
        private readonly IChoiceService _service;
        private readonly ValidationHelper _validationHelper;

        public ChoicesController(IChoiceService service, IValidator<CreateChoiceDTO> createValidator, ValidationHelper validationHelper)
        {
            _service = service;
            _validationHelper = validationHelper;
        }

        [HttpGet("{questionId}")]
        [ProducesResponseType(typeof(IEnumerable<ChoiceDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ChoiceDTO>>> GetChoices(Guid questionId)
        {
            var choices = await _service.GetAllChoicesAsync(questionId);
            return !choices.Any() ? NotFound() : Ok(choices);
        }

        [HttpGet("{questionId}/{choiceId}")]
        [ProducesResponseType(typeof(ChoiceDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ChoiceDTO>> GetQuestionChoice(Guid questionId, Guid choiceId)
        {
            var choices = await _service.GetAllChoicesAsync(questionId);
            var particularChoice = choices.FirstOrDefault(c => c.ChoiceId == choiceId);
            return particularChoice == null ? NotFound() : Ok(particularChoice);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ChoiceDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateChoice([FromBody] CreateChoiceDTO dto)
        {
            var validationResult = await _validationHelper.ValidateQueryAsync(dto);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            await _service.AddChoiceAsync(dto);
            return Created(); //CreatedAtAction(nameof(GetChoices), new { questionId = dto.QuestionId });
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(UpdateChoiceDTO), StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateChoice(Guid id, [FromBody] UpdateChoiceDTO dto)
        {
            var validationResult = await _validationHelper.ValidateQueryAsync(dto, id);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            await _service.UpdateChoiceAsync(id, dto);
            return NoContent();
        }

        //[HttpPatch("{id}")]
        //[ProducesResponseType(typeof(UpdateUserChoiceDTO), StatusCodes.Status204NoContent)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //[ProducesResponseType(StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(StatusCodes.Status403Forbidden)]
        //public async Task<IActionResult> UpdateUserChoice(Guid id, [FromBody] UpdateUserChoiceDTO dto)
        //{
        //    await _service.UpdateUserChoiceAsync(id, dto);
        //    return NoContent();
        //}

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteChoice(Guid id)
        {
            await _service.DeleteChoiceAsync(id);
            return NoContent();
        }
    }

}
