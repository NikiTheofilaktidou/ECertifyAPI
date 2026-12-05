using AutoMapper;
using ECertifyAPI.Application.DTOs;
using FluentValidation;
using FluentValidation.Results;

namespace ECertifyAPI.Validation
{
    public class ValidationHelper
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IMapper _mapper;
        public ValidationHelper(IServiceProvider serviceProvider, IMapper mapper)
        {
            _serviceProvider = serviceProvider;
            _mapper = mapper;
        }
        public async Task<ValidationResult> ValidateQueryAsync<T>(T dto, Guid? id =  null) 
        {
            var validationResult = new ValidationResult();
            var validator = _serviceProvider.GetService<IValidator<T>>(); //find the validator type

            if (validator == null)
                throw new InvalidOperationException($"No validator registered for {typeof(T).Name}.");

            // populate validation context data
            var context = new ValidationContext<T>(dto);
            if (id.HasValue)
                context.RootContextData["Id"] = id.Value;

            return await validator.ValidateAsync(context);
        }

        public async Task<IEnumerable<ValidationResult>>  ValidateQuestionAndChoicesAsync(QuestionDTO questionDTO, Guid? id = null)
        {
            var results = new List<ValidationResult>();

            if (id != null) //Update case
            {
                //Validate question
                var qValidationResult = await ValidateQueryAsync(questionDTO, id);
                results.AddRange(qValidationResult);
                
                //Validate choices
                var choiceDTOS = questionDTO.Choices.Select(c => _mapper.Map(c, new UpdateChoiceDTO())).ToList();
                var choiceValidator = _serviceProvider.GetRequiredService<IValidator<UpdateChoiceDTO>>();

                foreach (var choice in choiceDTOS)
                {
                    var choiceResult = await ValidateQueryAsync(choice, choice.ChoiceId);
                    results.AddRange(choiceResult);
                }
            }
            else //Insert case
            {
                //Validate question
                var qValidationResult = await ValidateQueryAsync(questionDTO);
                results.AddRange(qValidationResult);

                //Validate choices
                var choiceValidator = _serviceProvider.GetRequiredService<IValidator<ChoiceDTO>>();

                foreach (var choice in questionDTO.Choices)
                {
                    var choiceResult = await ValidateQueryAsync(choice, choice.ChoiceId);
                    results.AddRange(choiceResult);
                }
            }
            return results;
        }
    }
}
