using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TalentCasting.Filters
{
    public class PreventDuplicateParameterAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // 1. Cek duplikasi di Query String (URL)
            var queryKeys = context.HttpContext.Request.Query.Keys;
            if (HasDuplicates(queryKeys))
            {
                context.Result = new BadRequestObjectResult("Duplicate parameters detected in Query String.");
                return;
            }

            // 2. Cek duplikasi di Form Body (POST Data)
            if (context.HttpContext.Request.HasFormContentType)
            {
                var formKeys = context.HttpContext.Request.Form.Keys;
                if (HasDuplicates(formKeys))
                {
                    context.Result = new BadRequestObjectResult("Duplicate parameters detected in Form Data.");
                    return;
                }
            }

            base.OnActionExecuting(context);
        }

        private bool HasDuplicates(IEnumerable<string> keys)
        {
            return keys.GroupBy(k => k).Any(g => g.Count() > 1);
        }
    }
}
