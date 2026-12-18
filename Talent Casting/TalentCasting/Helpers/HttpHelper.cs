using Microsoft.AspNetCore.Http;

namespace TalentCasting.Helpers
{
    public static class HttpHelper
    {
        public static string GetClientIP(HttpContext context)
        {
            return context.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN";
        }
    }
}
