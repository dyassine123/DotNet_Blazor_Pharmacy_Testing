using Blazored.LocalStorage;
using FrontEnd.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace FrontEnd
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            try
            {
                var builder = WebAssemblyHostBuilder.CreateDefault(args);
                builder.RootComponents.Add<App>("#app");
                builder.RootComponents.Add<HeadOutlet>("head::after");

                var backendUrl = builder.Configuration["BackendUrl"] ?? "http://localhost:5102/";
                Console.WriteLine($"DEBUG: Frontend targeting BackendUrl: {backendUrl}");
                builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(backendUrl) });

                // registering services
                builder.Services.AddScoped<PatientService>();
                builder.Services.AddScoped<MedicationService>();
                builder.Services.AddScoped<PharmacistService>();
                builder.Services.AddScoped<PrescriptionService>();
                builder.Services.AddScoped<AuthService>();
                builder.Services.AddScoped<AnalyticsService>();
                builder.Services.AddScoped<PrescriptionAuditService>();
                builder.Services.AddScoped<MedicationTrackingService>();
                builder.Services.AddScoped<AuditService>();
                builder.Services.AddScoped<DashboardService>();

                // Authentication & Authorization Filtering 
                builder.Services.AddBlazoredLocalStorage();
                builder.Services.AddScoped<CustomAuthStateProvider>();
                builder.Services.AddScoped<AuthenticationStateProvider>(provider => provider.GetRequiredService<CustomAuthStateProvider>());
                builder.Services.AddAuthorizationCore();

                var host = builder.Build();
                await host.RunAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CRITICAL STARTUP ERROR] {ex}");
                throw;
            }
        }
    }
}
