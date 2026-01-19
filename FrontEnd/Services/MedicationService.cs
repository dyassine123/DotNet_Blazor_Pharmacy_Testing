using ProjetExamen.DTOs;
using System.Net.Http.Json;
using FrontEnd.Helpers;

namespace FrontEnd.Services
{
    public class MedicationService
    {
        private readonly HttpClient _http;

        public MedicationService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<MedicationDTO>> GetAllAsync()
        => await _http.GetSafeFromJsonAsync<List<MedicationDTO>>("api/medications") ?? new List<MedicationDTO>();

        public async Task<MedicationDTO?> GetByIdAsync(int id)
            => await _http.GetSafeFromJsonAsync<MedicationDTO>($"api/medications/{id}");

        public async Task<bool> DeleteAsync(int id)
        {
            var res = await _http.DeleteAsync($"api/medications/{id}");
            if (res.IsSuccessStatusCode)
                return true;

            var error = await res.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        public async Task CreateAsync(MedicationCreateDTO dto)
        {
            var response = await _http.PostAsJsonAsync("api/medications", dto);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error);
            }
        }

        public async Task UpdateAsync(int id, MedicationCreateDTO dto)
        {
            var response = await _http.PutAsJsonAsync($"api/medications/{id}", dto);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error);
            }
        }
    }

}
