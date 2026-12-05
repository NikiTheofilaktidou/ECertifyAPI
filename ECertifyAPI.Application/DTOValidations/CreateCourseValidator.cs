using ECertifyAPI.Application.DTOs;
using ECertifyAPI.Application.Interfaces.CoursesQuestionsChoices;
using FluentValidation;

namespace ECertifyAPI.Application.DTOValidations
{
    public class CreateCourseValidator : AbstractValidator<CreateCourseDTO>
    {
        private readonly ICourseRepository _courseRepository;
        public CreateCourseValidator(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;

            RuleFor(c => c.Title).NotEmpty().NotNull().WithMessage("Course title is required.").MaximumLength(100).WithMessage($"Course title must not exceed 100 characters.");

            RuleFor(x => x)
               .CustomAsync(async (createCourseDTO, context, cancellation) =>
               {
                   if (await _courseRepository.IsTitleDuplicateAsync(createCourseDTO.Title))
                   {
                       context.AddFailure(nameof(createCourseDTO.Title), $"A course with the title '{createCourseDTO.Title}' already exists.");
                   }
               });

            RuleFor(x => x.Description).NotEmpty().NotNull().WithMessage("Course description is required.").MaximumLength(500).WithMessage("Course description must not exceed 500 characters."); 
        }
    }
}
