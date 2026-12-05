using ECertifyAPI.Application.DTOs;
using ECertifyAPI.Application.Interfaces.CoursesQuestionsChoices;
using FluentValidation;

namespace ECertifyAPI.Application.DTOValidations
{
    public class CreateQuestionValidator : AbstractValidator<CreateQuestionDTO>
    {
        private readonly IQuestionRepository _questionRepository;
        public CreateQuestionValidator(IQuestionRepository questionRepository)
        {
            _questionRepository = questionRepository;

            RuleFor(q => q.CourseId).NotEmpty().WithMessage("CourseId must be a valid GUID.");

            RuleFor(q => q.QuestionText)
                .NotEmpty()
                .WithMessage("Question text is required.")
                .MaximumLength(500)
                .WithMessage("Question text cannot exceed 500 characters.");

            RuleFor(q => q)
                 .CustomAsync(async (questionDTO, context, cancellation) =>
                 {
                     if (await _questionRepository.IsQuestionDuplicateAsync(questionDTO.CourseId, questionDTO.QuestionText))
                     {
                         context.AddFailure(nameof(questionDTO.QuestionText), $"The question '{questionDTO.QuestionText}' already exists for this course.");
                     }
                 });

            RuleFor(q => q.DifficultyLevel)
                .NotEmpty()
                .WithMessage("Difficulty level is required.")
                .MaximumLength(20)
                .WithMessage("Difficulty level cannot exceed 20 characters.");
        }
    }

    public class UpdateQuestionValidator : AbstractValidator<UpdateQuestionDTO>
    {
        private readonly IQuestionRepository _questionRepository;
        public UpdateQuestionValidator(IQuestionRepository questionRepository)
        {
            _questionRepository = questionRepository;

            RuleFor(q => q.CourseId).NotEmpty().WithMessage("CourseId must be a valid GUID.");

            RuleFor(q => q.QuestionText)
               .NotEmpty()
               .WithMessage("Question text is required.")
               .MaximumLength(500)
               .WithMessage("Question text cannot exceed 500 characters.");

            RuleFor(q => q)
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

            RuleFor(q => q.DifficultyLevel)
                .NotEmpty()
                .WithMessage("Difficulty level is required.")
                .MaximumLength(20)
                .WithMessage("Difficulty level cannot exceed 20 characters.");
        }
    }
}
