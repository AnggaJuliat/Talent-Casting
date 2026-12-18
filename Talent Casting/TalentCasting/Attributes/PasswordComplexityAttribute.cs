using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace YourProject.Attributes
{
    public class PasswordComplexityAttribute : ValidationAttribute
    {
        private const string Pattern = @"^(?=.*[a-z])(?=.*\d)(?=.*[^A-Za-z0-9]).{15,}$";

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var password = value as string ?? "";

            if (!Regex.IsMatch(password, Pattern))
            {
                return new ValidationResult(
                    "Password must be at least 15 characters long and contain lowercase letters, numbers, and special characters."
                );
            }

            return ValidationResult.Success;
        }
    }
}
