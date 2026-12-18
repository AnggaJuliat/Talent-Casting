using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text.RegularExpressions;

namespace TalentCasting.Helpers
{
    public class SanitizeInputAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is string input && !string.IsNullOrWhiteSpace(input))
            {
                var decoded = WebUtility.HtmlDecode(input);

                var hasHtml = Regex.IsMatch(decoded, @"<.*?>", RegexOptions.IgnoreCase);
                var hasPhp = decoded.Contains("<?php") || decoded.Contains("?>");

                if (hasHtml || hasPhp)
                {
                    return new ValidationResult("Script or HTML/PHP tags are not allowed for security reasons.");
            }
            }

            return ValidationResult.Success;
    }
    }
}
