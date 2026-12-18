using Newtonsoft.Json.Linq;
using TalentCasting.Shared.Models;

namespace TalentCasting.Services
{
    public interface ICompanyService
    {
        Task<List<DataCompanyModels>> GetCompanyAsync();
    }

    public class CompanyService : ICompanyService
    {
        private readonly ApiService _api;
        private readonly IConfiguration _configuration;

        public CompanyService(ApiService api, IConfiguration configuration)
        {
            _api = api;
            _configuration = configuration;
        }

        public async Task<List<DataCompanyModels>> GetCompanyAsync()
        {
            if (_configuration.GetValue<bool>("DemoMode") ||
                string.IsNullOrWhiteSpace(_configuration["ApiSettings:CompanyApiDev"]))
            {
                return new List<DataCompanyModels>
                {
                    new() { Unit = "PT Twinscorp Holding Tbk" },
                    new() { Unit = "PT Twinscorp Digital Media" },
                    new() { Unit = "PT Twinscorp Broadcast Network" },
                    new() { Unit = "PT Twinscorp Creative Studio" },
                    new() { Unit = "PT Twinscorp Entertainment" }
                };
            }

            var response = await _api.GetAsync<JObject>(
                "ApiSettings:CompanyApiDev",
                "ApiSettings:CompanyApiProd",
                "ApiSettings:CompanyToken"
            );

            var list = new List<DataCompanyModels>();
            if (response == null) return list;

            bool success = response.Value<bool?>("success") ?? true;
            var data = response["data"];

            if (success && data != null)
            {
                foreach (var item in data)
                {
                    list.Add(new DataCompanyModels
                    {
                        Unit = item["name"]?.ToString() ?? ""
                    });
                }
            }

            return list;
        }
    }
}
