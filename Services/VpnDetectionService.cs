using System.Net.Http;
using System.Text.Json;

namespace SpamDetectionAPI.Services
{
    public class VpnDetectionService
    {
        private readonly HttpClient _httpClient;

        public VpnDetectionService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> IsVpnOrProxyAsync(string ip)
        {
            // Skip localhost during development
            if (ip == "127.0.0.1" || ip == "::1")
            {
                return false;
            }

            string apiKey = "YOUR_API_KEY";

            var url = $"https://www.ipqualityscore.com/api/json/ip/{apiKey}/{ip}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return false;

            var json = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);

            bool proxy = doc.RootElement.GetProperty("proxy").GetBoolean();
            bool vpn = doc.RootElement.GetProperty("vpn").GetBoolean();
            bool tor = doc.RootElement.GetProperty("tor").GetBoolean();

            return proxy || vpn || tor;
        }
    }
}