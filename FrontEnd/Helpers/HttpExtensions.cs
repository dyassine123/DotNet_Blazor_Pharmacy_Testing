using System.Net.Http.Json;
using System.Net;

namespace FrontEnd.Helpers
{
    public static class HttpExtensions
    {
        public static async Task<T?> ReadSafeAsJsonAsync<T>(this HttpResponseMessage response)
        {
            if (response.StatusCode == HttpStatusCode.NoContent)
            {
                return default;
            }

            if (!response.IsSuccessStatusCode)
            {
                return default;
            }

            try
            {
                var content = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(content))
                {
                    return default;
                }

                // Guard against HTML responses (common for 404/500 errors)
                var trimmed = content.TrimStart();
                if (trimmed.StartsWith("<"))
                {
                    Console.WriteLine($"[JSON ERROR] Received HTML instead of JSON from {response.RequestMessage?.RequestUri}. First 50 chars: {trimmed.Substring(0, Math.Min(50, trimmed.Length))}");
                    return default;
                }

                return System.Text.Json.JsonSerializer.Deserialize<T>(content, new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[JSON ERROR] Deserialization failed: {ex.Message}");
                return default;
            }
        }

        public static async Task<T?> GetSafeFromJsonAsync<T>(this HttpClient http, string url)
        {
            try
            {
                var response = await http.GetAsync(url);
                return await response.ReadSafeAsJsonAsync<T>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] Failed to fetch from {url}: {ex.Message}");
                return default;
            }
        }
    }
}
