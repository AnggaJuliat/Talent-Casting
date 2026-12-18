using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TalentCasting.Services.Interfaces;

namespace TalentCasting.Filters
{
    public class ValidateOriginFilter :IActionFilter
    {
        private readonly IOriginDomainService _originValidator;

        public ValidateOriginFilter(IOriginDomainService originValidator)
        {
            _originValidator = originValidator;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var isValid = _originValidator.IsValid(context.HttpContext.Request);

            if (!isValid)
            {
                context.Result = new StatusCodeResult(StatusCodes.Status403Forbidden);
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}
