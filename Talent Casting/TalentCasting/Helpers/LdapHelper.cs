using System.DirectoryServices.Protocols;
using System.Net;

namespace TalentCasting.Helpers
{
    public static class LdapHelper
    {
        private static string Sanitize(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "";
            return input
                .Replace("\\", "\\5c")
                .Replace("*", "\\2a")
                .Replace("(", "\\28")
                .Replace(")", "\\29")
                .Replace("\0", "");
        }

        public static bool IsAuthenticated(string email, string password, IConfiguration? configuration = null)
        {
            try
            {
                bool isDemoMode = configuration?.GetValue<bool>("DemoMode") ?? true;
                string ldapServer = configuration?["Ldap:Server"] ?? string.Empty;

                if (isDemoMode || string.IsNullOrWhiteSpace(ldapServer))
                {
                    return password == "Demo123!";
                }

                email = Sanitize(email);

                var identifier = new LdapDirectoryIdentifier(ldapServer);

                using var connection = new LdapConnection(identifier)
                {
                    AuthType = AuthType.Basic
                };

                var credential = new NetworkCredential(email, password);

                connection.Credential = credential;

                connection.Bind();

                return true;
            }
            catch (LdapException)
            {
                return false;
            }
            catch
            {
                throw;
            }
        }
    }
}
