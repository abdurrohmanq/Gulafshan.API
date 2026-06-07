using System.Net.Http.Json;

namespace Gulafshan.Client
{
    public class GulafshanClient(HttpClient http) : IGulafshanClient
    {
        private readonly HttpClient http = http;

        public async Task<Guid> GetCustomerId(Guid userId)
        {
            var response = await http.GetAsync($"/api/v1/customers/user/{userId}");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return Guid.Parse(content);
        }

        public async Task<(Guid SellerId, Guid StoreId)> GetSellerIds(Guid userId)
        {
            var response = await http.GetAsync($"/api/v1/sellers/user/{userId}");
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<SellerIdsResponse>();
            return (result!.SellerId, result.StoreId);
        }

        private sealed record SellerIdsResponse(Guid SellerId, Guid StoreId);
    }
}
