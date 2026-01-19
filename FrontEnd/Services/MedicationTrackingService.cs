using ProjetExamen.DTOs;
using System.Net.Http.Json;
using FrontEnd.Helpers;

namespace FrontEnd.Services
{
    public class MedicationTrackingService
    {
    private readonly HttpClient _http;
    public MedicationTrackingService(HttpClient http) { _http = http; }

    public async Task<IEnumerable<MedicationTrackingDTO>> GetAll(int page = 1, int pageSize = 20, int? patientId = null, int? medicationId = null)
    {
        var url = $"api/medication-tracking?page={page}&pageSize={pageSize}&patientId={(patientId?.ToString() ?? "")}&medicationId={(medicationId?.ToString() ?? "")}";
        var result = await _http.GetSafeFromJsonAsync<IEnumerable<MedicationTrackingDTO>>(url);
        return result ?? new List<MedicationTrackingDTO>();
    }

    public async Task<MedicationTrackingDTO?> GetById(int id)
    {
        return await _http.GetSafeFromJsonAsync<MedicationTrackingDTO>($"api/medication-tracking/{id}");
    }

    public async Task<HttpResponseMessage> Create(MedicationTrackingCreateDTO dto)
    {
        return await _http.PostAsJsonAsync("api/medication-tracking", dto);
    }

    public async Task<HttpResponseMessage> Update(int id, MedicationTrackingUpdateDTO dto)
    {
        return await _http.PutAsJsonAsync($"api/medication-tracking/{id}", dto);
    }

    public async Task<HttpResponseMessage> Delete(int id)
    {
        return await _http.DeleteAsync($"api/medication-tracking/{id}");
    }
    }
}