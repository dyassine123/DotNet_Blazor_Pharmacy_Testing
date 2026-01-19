using ProjetExamen.DTOs;
using System.Net.Http.Json;
using FrontEnd.Helpers;

namespace FrontEnd.Services
{
    public class PrescriptionAuditService
    {
        private readonly HttpClient _http;
        public PrescriptionAuditService(HttpClient http) { _http = http; }

        public async Task<IEnumerable<PrescriptionAuditDTO>> GetByPrescription(int prescriptionId) =>
            await _http.GetSafeFromJsonAsync<IEnumerable<PrescriptionAuditDTO>>($"api/prescription-audits/by-prescription/{prescriptionId}") ?? Enumerable.Empty<PrescriptionAuditDTO>();
    }
}
