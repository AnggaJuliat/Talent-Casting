using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml.Utils;

namespace TalentCasting.Filters
{
    public class ValidateOriginAttribute : TypeFilterAttribute
    {
        public ValidateOriginAttribute() : base(typeof(ValidateOriginFilter))
        {
        }
    }
}

