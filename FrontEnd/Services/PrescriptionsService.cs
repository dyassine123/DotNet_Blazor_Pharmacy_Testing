using System.Net.Http.Json;
using ProjetExamen.DTOs;
using FrontEnd.Helpers;

namespace FrontEnd.Services
{
    public class PrescriptionService
    {
        private readonly HttpClient _http;

        public PrescriptionService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<PrescriptionDTO>> GetAllAsync()
        {
            var result = await _http.GetSafeFromJsonAsync<List<PrescriptionDTO>>("api/prescriptions");
            return result ?? new List<PrescriptionDTO>();
        }

        public async Task<PrescriptionDTO?> GetByIdAsync(int id)
        {
            return await _http.GetSafeFromJsonAsync<PrescriptionDTO>($"api/prescriptions/{id}");
        }

        public async Task<(bool Success, string? ErrorMessage)> AddAsync(PrescriptionCreateDTO dto)
        {
            try
            {
                var resp = await _http.PostAsJsonAsync("api/prescriptions", dto);
                if (resp.IsSuccessStatusCode)
                {
                    return (true, null);
                }
                else
                {
                    var error = await resp.Content.ReadAsStringAsync();
                    return (false, error);
                }
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateAsync(int id, PrescriptionUpdateDTO dto)
        {
            try
            {
                var resp = await _http.PutAsJsonAsync($"api/prescriptions/{id}", dto);
                if (resp.IsSuccessStatusCode)
                {
                    return (true, null);
                }
                else
                {
                    var error = await resp.Content.ReadAsStringAsync();
                    return (false, error);
                }
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var resp = await _http.DeleteAsync($"api/prescriptions/{id}");
                return resp.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}