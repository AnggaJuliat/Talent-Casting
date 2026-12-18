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
                // 1. Decode dulu buat cegah bypass pakai HTML entities
                var decoded = WebUtility.HtmlDecode(input);

                // 2. Cek apakah mengandung tag HTML/Script atau PHP
                // Pattern ini mendeteksi segala sesuatu di antara < dan >
                var hasHtml = Regex.IsMatch(decoded, @"<.*?>", RegexOptions.IgnoreCase);
                var hasPhp = decoded.Contains("<?php") || decoded.Contains("?>");

                if (hasHtml || hasPhp)
                {
                    // Kasih pesan error kalau terdeteksi script jahat
                    return new ValidationResult("Script or HTML/PHP tags are not allowed for security reasons.");
            }
            }

            return ValidationResult.Success;
    }
    }
}
