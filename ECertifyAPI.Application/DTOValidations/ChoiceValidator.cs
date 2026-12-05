using ECertifyAPI.Application.DTOs;
using ECertifyAPI.Application.Interfaces.CoursesQuestionsChoices;
using FluentValidation;

namespace ECertifyAPI.Application.DTOValidations
{
    public class ChoiceValidator : AbstractValidator<CreateChoiceDTO>
    {
        private readonly IChoiceRepository _choiceRepository;
        public ChoiceValidator(IChoiceRepository choiceRepository)
        {
            _choiceRepository = choiceRepository;

            RuleFor(c => c.ChoiceText)
                .NotEmpty()
                .WithMessage("Choice text is required.")
                .MaximumLength(200)
                .WithMessage("Choice text cannot exceed 200 characters.");

            RuleFor(x => x)
               .CustomAsync(async (createChoiceDTO, context, cancellation) =>
               {
                   if (await _choiceRepository.IsChoiceDuplicateAsync(createChoiceDTO.QuestionId, createChoiceDTO.ChoiceText))
                   {
                       context.AddFailure(nameof(createChoiceDTO.ChoiceText), $"The choice '{createChoiceDTO.ChoiceText}' already exists for the question.");
                   }
               });

            RuleFor(c => c.QuestionId).NotEmpty().WithMessage("QuestionId must be a valid GUID.");
        }
    }

    public class UpdateChoiceValidator : AbstractValidator<UpdateChoiceDTO>
    {
        private readonly IChoiceRepository _choiceRepository;
        public UpdateChoiceValidator(IChoiceRepository choiceRepository)
        {
            _choiceRepository = choiceRepository;

            RuleFor(c => c.ChoiceText)
           .NotEmpty()
           .WithMessage("Choice text is required.")
           .MaximumLength(200)
           .WithMessage("Choice text cannot exceed 200 characters.");

            RuleFor(x => x)
               .CustomAsync(async (createChoiceDTO, context, cancellation) =>
               {
                   Guid? choiceID = null;

                   if (context.RootContextData.TryGetValue("Id", out var id))
                       choiceID = (Guid)id;

                   if (await _choiceRepository.IsChoiceDuplicateAsync(createChoiceDTO.QuestionId, createChoiceDTO.ChoiceText, choiceID))
                   {
                       context.AddFailure(nameof(createChoiceDTO.ChoiceText), $"The choice '{createChoiceDTO.ChoiceText}' already exists for the question.");
                   }
               });
        }
    }

}
