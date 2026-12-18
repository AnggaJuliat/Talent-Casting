using System.Text.RegularExpressions;

namespace TalentCasting.Helpers
{
    public class PassHelper
    {
        private static readonly Regex PasswordRegex =
           new Regex(@"^(?=.*[a-z])(?=.*\d)(?=.*[^A-Za-z0-9]).{15,}$", RegexOptions.Compiled);

        public static bool IsPasswordValid(string password)
        {
            return PasswordRegex.IsMatch(password ?? "");
        }
    }
}
