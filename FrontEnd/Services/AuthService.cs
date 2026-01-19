using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using ProjetExamen.DTOs;
using FrontEnd.Helpers;

namespace FrontEnd.Services
{
    public class AuthService
    {
        private readonly HttpClient _http;
        private readonly ILocalStorageService _localStorage;
        private readonly AuthenticationStateProvider _authStateProvider;

        public string? Token { get; private set; }
        public string? UserId { get; private set; }
        public int? PharmacistId { get; private set; }
        public List<string> Roles { get; private set; } = new();
        public string? Email { get; private set; }

        public AuthService(
            HttpClient http,
            ILocalStorageService localStorage,
            AuthenticationStateProvider authStateProvider)
        {
            _http = http;
            _localStorage = localStorage;
            _authStateProvider = authStateProvider;
        }

        /// <summary>
        /// Login user and notify auth state
        /// </summary>
        public async Task<bool> LoginAsync(LoginDTO dto)
        {
            var response = await _http.PostAsJsonAsync("api/auth/login", dto);
            if (!response.IsSuccessStatusCode)
                return false;

            var auth = await response.ReadSafeAsJsonAsync<AuthResponseDTO>();
            if (auth == null) return false;

            // Save token and user info
            Token = auth.Token;
            UserId = auth.UserId;
            PharmacistId = auth.PharmacistId;
            Roles = auth.Roles?.ToList() ?? new List<string>();
            Email = auth.Email;

            // Persist token
            await _localStorage.SetItemAsync("authToken", Token);

            // Attach JWT to HttpClient
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", Token);

            // Notify Blazor auth state
            if (_authStateProvider is CustomAuthStateProvider customAuth)
            {
                await customAuth.MarkUserAsAuthenticated(Token);
            }

            return true;
        }

        /// <summary>
        /// Initialize service from saved token
        /// </summary>
        public async Task InitializeAsync()
        {
            try
            {
                var saved = await _localStorage.GetItemAsync<string>("authToken");
                if (!string.IsNullOrWhiteSpace(saved))
                {
                    Token = saved;

                    _http.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", Token);

                    // Notify auth state
                    if (_authStateProvider is CustomAuthStateProvider customAuth)
                    {
                        await customAuth.MarkUserAsAuthenticated(Token);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AUTH ERROR] Failed to initialize from local storage: {ex.Message}");
                // If corrupted, clear it
                await _localStorage.RemoveItemAsync("authToken");
            }
        }

        /// <summary>
        /// Logout user and clear auth state
        /// </summary>
        public async Task LogoutAsync()
        {
            Token = null;
            UserId = null;
            PharmacistId = null;
            Email = null;
            Roles.Clear();

            await _localStorage.RemoveItemAsync("authToken");
            _http.DefaultRequestHeaders.Authorization = null;

            if (_authStateProvider is CustomAuthStateProvider customAuth)
            {
                await customAuth.MarkUserAsLoggedOut();
            }
        }

        /// <summary>
        /// Check if user has a specific role
        /// </summary>
        public bool IsInRole(string role) =>
            !string.IsNullOrWhiteSpace(role) && Roles.Contains(role);

        /// <summary>
        /// Check if user is authenticated
        /// </summary>
        public bool IsAuthenticated =>
            !string.IsNullOrWhiteSpace(Token);
    }
}
