namespace FrontEnd.Services
{
    using ProjetExamen.DTOs;
    using System.Net.Http.Json;
    using FrontEnd.Helpers;

    public class PharmacistService
    {
        private readonly HttpClient _http;

        public PharmacistService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<PharmacistDTO>> GetAllAsync()
        {
            var result = await _http.GetSafeFromJsonAsync<List<PharmacistDTO>>("api/pharmacists");
            return result ?? new List<PharmacistDTO>();
        }

        public async Task<PharmacistDTO?> GetByIdAsync(int id)
        {
            return await _http.GetSafeFromJsonAsync<PharmacistDTO>($"api/pharmacists/{id}");
        }

        public async Task<bool> AddAsync(PharmacistCreateDTO pharmacist)
        {
            var response = await _http.PostAsJsonAsync("api/pharmacists", pharmacist);
            if (response.IsSuccessStatusCode)
            {
                return true;
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error);
            }
        }

        public async Task<bool> UpdateAsync(PharmacistDTO pharmacist)
        {
            var response = await _http.PutAsJsonAsync($"api/pharmacists/{pharmacist.PharmacistId}", pharmacist);
            if (response.IsSuccessStatusCode)
            {
                return true;
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error); 
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _http.DeleteAsync($"api/pharmacists/{id}");
            if (response.IsSuccessStatusCode)
            {
                return true;
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error); 
            }
        }
    }

}
