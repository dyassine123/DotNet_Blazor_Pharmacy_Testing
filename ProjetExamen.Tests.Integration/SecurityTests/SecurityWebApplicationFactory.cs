using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProjetExamen.Data;
using System.Linq;

namespace ProjetExamen.Tests.Integration.SecurityTests
{
    public class SecurityWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
    {
        private readonly string _dbName = $"SecurityDb_{System.Guid.NewGuid()}";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            // Use Development to avoid the "Test" environment auto-auth middleware in Program.cs
            builder.UseEnvironment("Development");
            
            builder.ConfigureServices(services =>
            {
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

                services.AddDbContext<ApplicationDbContext>(options =>
                {
                    options.UseInMemoryDatabase(_dbName);
                });
                
                // We do NOT add the TestAuthHandler or mock Audit services aggressively if not needed, 
                // but we might need to mock IAuditService if it writes to file or something complex.
                // For now, assume InMemory is enough.
                
                 var auditMock = new Moq.Mock<ProjetExamen.Services.IAuditService>();
                 services.AddSingleton(auditMock.Object);
                 var presMock = new Moq.Mock<ProjetExamen.Services.IPrescriptionAuditService>();
                 services.AddSingleton(presMock.Object);
            });
        }
    }
}
