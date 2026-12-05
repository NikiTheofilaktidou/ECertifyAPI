using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ECertifyAPI.Validation
{
    public class ValidationFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            foreach (var argument in context.ActionArguments)
            {
                if (argument.Value == null)
                {
                    context.ModelState.AddModelError(argument.Key, $"{argument.Key} is required.");
                    continue;
                }

                var validatorType = typeof(IValidator<>).MakeGenericType(argument.Value.GetType());

                var validator = context.HttpContext.RequestServices.GetService(validatorType) as IValidator;

                if (validator is not null)
                {
                    var validationResult = await validator.ValidateAsync(new ValidationContext<object>(argument.Value));

                    if (!context.ModelState.IsValid)
                    {
                        var errors = validationResult.Errors.Select(e => new
                        {
                            e.PropertyName,
                            e.ErrorMessage
                        });

                        context.Result = new BadRequestObjectResult(errors);
                        return;
                    }
                }
            }

            await next();
        }
    }

}
