using ECertifyAPI.Application.DTOs;
using ECertifyAPI.Application.Interfaces.CoursesQuestionsChoices;
using FluentValidation;

namespace ECertifyAPI.Application.DTOValidations
{
    public class QChoiceValidator : AbstractValidator<ChoiceDTO>
    {
        public QChoiceValidator()
        { 
            RuleFor(c => c.ChoiceText)
             .NotEmpty()
             .WithMessage("Choice text is required.")
             .MaximumLength(200)
             .WithMessage("Choice text cannot exceed 200 characters.");
        }
    }

    public class CQuestionValidator : AbstractValidator<QuestionDTO>
    {
        private readonly IQuestionRepository _questionRepository;
        public CQuestionValidator(IQuestionRepository questionRepository)
        {
            _questionRepository = questionRepository;
            RuleFor(x => x.QuestionText).NotEmpty().WithMessage("Question text is required.");

            RuleFor(x => x)
               .CustomAsync(async (questionDTO, context, cancellation) =>
               {
                   Guid? questionID = null;

                   if (context.RootContextData.TryGetValue("Id", out var id))
                       questionID = (Guid)id;

                   if (await _questionRepository.IsQuestionDuplicateAsync(questionDTO.CourseId, questionDTO.QuestionText, questionID))
                   {
                       context.AddFailure(nameof(questionDTO.QuestionText), $"The question '{questionDTO.QuestionText}' already exists for this course.");
                   }
               });

            RuleFor(x => x.DifficultyLevel).NotEmpty().WithMessage("Difficulty level is required.");
        }
    }
}
