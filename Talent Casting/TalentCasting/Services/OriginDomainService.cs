using Microsoft.Extensions.Options;
using TalentCasting.Services.Interfaces;
using TalentCasting.Shared.Models;


namespace TalentCasting.Services
{
    public class OriginDomainService : IOriginDomainService
    {
        private readonly List<string> _allowedOrigins;

        public OriginDomainService(IOptions<SecuritySettings> options)
        {
            _allowedOrigins = options.Value.AllowedOrigins ?? new List<string>();
        }

        public bool IsValid(HttpRequest request)
        {
            if (_allowedOrigins == null || !_allowedOrigins.Any())
                return false;

            var origin = request.Headers["Origin"].FirstOrDefault();
            var referer = request.Headers["Referer"].FirstOrDefault();

            // Untuk GET / redirect / buka page langsung
            if (HttpMethods.IsGet(request.Method))
            {
                if (string.IsNullOrWhiteSpace(origin) && string.IsNullOrWhiteSpace(referer))
                    return true;
            }

            // Untuk non-GET, kalau dua-duanya kosong, tolak
            if (string.IsNullOrWhiteSpace(origin) && string.IsNullOrWhiteSpace(referer))
                return false;

            if (!string.IsNullOrWhiteSpace(origin))
            {
                if (!Uri.TryCreate(origin, UriKind.Absolute, out var originUri))
                    return false;

                var validOrigin = _allowedOrigins.Any(x =>
                {
                    if (!Uri.TryCreate(x, UriKind.Absolute, out var allowedUri))
                        return false;

                    return string.Equals(originUri.Scheme, allowedUri.Scheme, StringComparison.OrdinalIgnoreCase)
                        && string.Equals(originUri.Host, allowedUri.Host, StringComparison.OrdinalIgnoreCase)
                        && originUri.Port == allowedUri.Port;
                });

                if (!validOrigin)
                    return false;
            }

            if (!string.IsNullOrWhiteSpace(referer))
            {
                if (!Uri.TryCreate(referer, UriKind.Absolute, out var refererUri))
                    return false;

                var validReferer = _allowedOrigins.Any(x =>
                {
                    if (!Uri.TryCreate(x, UriKind.Absolute, out var allowedUri))
                        return false;

                    return string.Equals(refererUri.Scheme, allowedUri.Scheme, StringComparison.OrdinalIgnoreCase)
                        && string.Equals(refererUri.Host, allowedUri.Host, StringComparison.OrdinalIgnoreCase)
                        && refererUri.Port == allowedUri.Port;
                });

                if (!validReferer)
                    return false;
            }

            return true;
        }
    }
}
