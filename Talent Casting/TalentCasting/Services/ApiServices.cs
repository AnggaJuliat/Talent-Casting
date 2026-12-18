using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;

namespace TalentCasting.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly bool _isDevelopment;

        public ApiService(HttpClient httpClient, IConfiguration config, IHostEnvironment env)
        {
            _httpClient = httpClient;
            _config = config;
            _isDevelopment = env.IsDevelopment();
        }

        public async Task<T?> GetAsync<T>(string devUrlKey, string prodUrlKey, string? tokenKey = null)
        {
            try
            {
                string url = _isDevelopment
                    ? _config[devUrlKey]!
                    : _config[prodUrlKey]!;

                string? token = tokenKey != null ? _config[tokenKey] : null;

                using var req = new HttpRequestMessage(HttpMethod.Get, url);
                req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                if (!string.IsNullOrEmpty(token))
                    req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var res = await _httpClient.SendAsync(req);
                if (!res.IsSuccessStatusCode)
                    return default;

                var json = await res.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(json);
            }
            catch
            {
                return default;
            }
        }
    }
}
