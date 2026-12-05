using ECertifyAPI.Application.DTOs;
using ECertifyAPI.Application.Interfaces.CoursesQuestionsChoices;
using FluentValidation;

namespace ECertifyAPI.Application.DTOValidations
{
    public class UpdateCourseValidator : AbstractValidator<UpdateCourseDTO>
    {
        private readonly ICourseRepository _courseRepository;
        public UpdateCourseValidator(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;

            RuleFor(c => c.Title).NotEmpty().NotNull().WithMessage("Course title is required.").MaximumLength(100).WithMessage("Course title must not exceed 100 characters.");

            RuleFor(x => x)
               .CustomAsync(async (updateCourseDTO, context, cancellation) =>
               {
                   Guid? courseID = null;

                   if (context.RootContextData.TryGetValue("Id", out var id))
                       courseID = (Guid)id;

                   if (await _courseRepository.IsTitleDuplicateAsync(updateCourseDTO.Title, courseID))
                   {
                       context.AddFailure(nameof(updateCourseDTO.Title), $"A course with the title '{updateCourseDTO.Title}' already exists.");
                   }
               });

            RuleFor(x => x.Description).NotEmpty().NotNull().WithMessage("Course description is required.").MaximumLength(500).WithMessage("Course description must not exceed 500 characters.");
        }
    }

    public class UpdateCourseDescriptionValidator : AbstractValidator<UpdateCourseDescriptionDTO>
    {
        public UpdateCourseDescriptionValidator()
        {
            RuleFor(x => x.Description).NotEmpty().NotNull().WithMessage("Course description is required.").MaximumLength(500).WithMessage("Course description must not exceed 500 characters.");
        }
    }
}
