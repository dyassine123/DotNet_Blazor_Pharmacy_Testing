namespace FrontEnd.Services
{
    using ProjetExamen.DTOs;
    using System.Net.Http.Json;
    using FrontEnd.Helpers;

    public class PatientService
    {
        private readonly HttpClient _http;

        public PatientService(HttpClient http)
        {
            _http = http;
        }

        // GET ALL
        public async Task<List<PatientDTO>> GetAllAsync()
        {
            var response = await _http.GetSafeFromJsonAsync<List<PatientDTO>>("api/patients");
            return response ?? new List<PatientDTO>();
        }

        // GET BY ID
        public async Task<PatientDTO?> GetByIdAsync(int id)
        {
            return await _http.GetSafeFromJsonAsync<PatientDTO>($"api/patients/{id}");
        }

        // CREATE
        public async Task<PatientDTO?> CreateAsync(PatientCreateDTO dto)
        {
            var response = await _http.PostAsJsonAsync("api/patients", dto);
            if (response.IsSuccessStatusCode)
            {
                return await response.ReadSafeAsJsonAsync<PatientDTO>();
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error); // throw error to display in component
            }
        }

        // UPDATE
        public async Task<bool> UpdateAsync(int id, PatientUpdateDTO dto)
        {
            var response = await _http.PutAsJsonAsync($"api/patients/{id}", dto);
            if (response.IsSuccessStatusCode) return true;
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        // DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _http.DeleteAsync($"api/patients/{id}");
            if (response.IsSuccessStatusCode) return true;
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }

}
