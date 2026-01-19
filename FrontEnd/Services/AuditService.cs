using System.Net.Http.Json;
using System.Text.Json;
using FrontEnd.Helpers;

namespace FrontEnd.Services
{
    public class AuditService 
    {
        private readonly HttpClient _http;

        public AuditService(HttpClient http)
        {
            _http = http;
        }

        public async Task<AuditResponseDto> GetAuditsAsync(int page, int pageSize, string? tableFilter = null, string? actionFilter = null, string? pharmacistFilter = null)
        {
            var url = $"api/logs?page={page}&pageSize={pageSize}";

            if (!string.IsNullOrWhiteSpace(tableFilter))
                url += $"&tableName={Uri.EscapeDataString(tableFilter)}";

            if (!string.IsNullOrWhiteSpace(actionFilter))
                url += $"&action={Uri.EscapeDataString(actionFilter)}";

            if (!string.IsNullOrWhiteSpace(pharmacistFilter))
                url += $"&pharmacist={Uri.EscapeDataString(pharmacistFilter)}";

            var response = await _http.GetSafeFromJsonAsync<AuditResponseDto>(url);

            return response ?? new AuditResponseDto();
        }
    }

    public class AuditResponseDto
    {
        public AuditLogDto[] Items { get; set; } = Array.Empty<AuditLogDto>();
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }

    public class AuditLogDto
    {
        public int Id { get; set; }
        public string TableName { get; set; } = "";
        public string Action { get; set; } = "";
        public int? PharmacistId { get; set; }
        public string PharmacistName { get; set; } = "";
        public DateTime Timestamp { get; set; }
        public string? AuditData { get; set; }
    }
}
