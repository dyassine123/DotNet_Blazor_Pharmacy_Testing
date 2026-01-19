using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using ProjetExamen.Data;
using ProjetExamen.Tests.Integration.Helpers;

namespace ProjetExamen.Tests.Performance
{
    // Reuse the CustomWebApplicationFactory from Integration tests or duplicate it here to avoid dependency
    public class PerformanceHelper<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
    {
        private readonly string _dbName = $"PerfDb_{System.Guid.NewGuid()}";

         protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Test");
            
            builder.ConfigureServices(services =>
            {
                // Remove ALL DbContext-related registrations
                var dbContextDescriptors = services.Where(d => 
                    d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>) ||
                    d.ServiceType == typeof(ApplicationDbContext) ||
                    d.ServiceType.Name.Contains("DbContext") ||
                    d.ServiceType.Name.Contains("Database"))
                    .ToList();
                
                foreach (var descriptor in dbContextDescriptors)
                {
                    services.Remove(descriptor);
                }
                
                services.AddDbContext<ApplicationDbContext>(opts => opts.UseInMemoryDatabase(_dbName));
                
            });
        }
    }

    public class ResponseTimeTests : IClassFixture<PerformanceHelper<Program>>
    {
        private readonly MedicationClient _medicationClient;

        public ResponseTimeTests(PerformanceHelper<Program> factory)
        {
            _medicationClient = new MedicationClient(factory.CreateClient());
            // Authenticate using real admin credentials
            _medicationClient.AuthenticateAsync("admin@local.com", "Admin123!").Wait();
        }

        [Fact]
        public async Task API_Medications_Load_Under_2_Seconds()
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act
            var response = await _medicationClient.GetAllAsync();

            // Assert
            stopwatch.Stop();
            response.EnsureSuccessStatusCode();
            
            // Simple assertion: API should respond fast
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(2000, "Medications API should respond within 2 seconds");
        }
    }

    // Test authentication handler for bypassing auth in tests
    public class TestAuthHandler : Microsoft.AspNetCore.Authentication.AuthenticationHandler<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions>
    {
        public TestAuthHandler(Microsoft.Extensions.Options.IOptionsMonitor<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions> options,
            Microsoft.Extensions.Logging.ILoggerFactory logger, System.Text.Encodings.Web.UrlEncoder encoder, Microsoft.AspNetCore.Authentication.ISystemClock clock)
            : base(options, logger, encoder, clock)
        {
        }

        protected override System.Threading.Tasks.Task<Microsoft.AspNetCore.Authentication.AuthenticateResult> HandleAuthenticateAsync()
        {
            var claims = new[] 
            { 
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, "TestUser"),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, "ADMIN"),
                new System.Security.Claims.Claim("PharmacistId", "1"),
                new System.Security.Claims.Claim("PharmacistName", "Test Pharmacist")
            };
            var identity = new System.Security.Claims.ClaimsIdentity(claims, "Test");
            var principal = new System.Security.Claims.ClaimsPrincipal(identity);
            var ticket = new Microsoft.AspNetCore.Authentication.AuthenticationTicket(principal, "Test");

            return System.Threading.Tasks.Task.FromResult(Microsoft.AspNetCore.Authentication.AuthenticateResult.Success(ticket));
        }
    }
}
