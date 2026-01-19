using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Moq;
using ProjetExamen.Data;
using ProjetExamen.Models;
using ProjetExamen.Services;
using ProjetExamen.Tests.Unit.Helpers;
using Xunit;
using Xunit.Abstractions;

namespace ProjetExamen.Tests.Unit.ServicesTests
{
    public class DashboardServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly DashboardService _dashboardService;
        private readonly TestLogger _logger;
        private readonly ITestOutputHelper _output;

        public DashboardServiceTests(ITestOutputHelper output)
        {
            _output = output;
            _logger = new TestLogger("DashboardServiceTests", output);

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: $"DashboardTestDb_{Guid.NewGuid()}")
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            _dbContext = new ApplicationDbContext(options);
            _dashboardService = new DashboardService(_dbContext);
        }

        [Fact]
        public async Task GetDashboardAsync_ValidData_ReturnsStats()
        {
            // ARRANGE
            _dbContext.Medications.AddRange(
                new Medication { MedicationId = 1, Nom = "M1", Stock = 5, NomGenerique = "G1", Fabricant = "F1", Forme = "F", Dosage = "D", UnitéDosage = "U", ClasseTherapeutique = "C", Description = "D" },
                new Medication { MedicationId = 2, Nom = "M2", Stock = 20, NomGenerique = "G2", Fabricant = "F2", Forme = "F", Dosage = "D", UnitéDosage = "U", ClasseTherapeutique = "C", Description = "D" }
            );

            _dbContext.Patients.Add(new Patient { PatientId = 1, Nom = "P1", Prenom = "P1", Sexe = "M", Adresse = "A1", Telephone = "T1", Email = "E1" });

            _dbContext.Prescriptions.Add(new Prescription
            {
                PrescriptionId = 1,
                PatientId = 1,
                PharmacistId = 1,
                DatePrescription = DateTime.UtcNow,
                Statut = "VALIDATED",
                Details = new List<PrescriptionDetail>
                {
                    new PrescriptionDetail { MedicationId = 1, Quantite = 5, Posologie = "Daily" }
                }
            });

            await _dbContext.SaveChangesAsync();

            // ACT
            var result = await _dashboardService.GetDashboardAsync(lowStockThreshold: 10);

            // ASSERT
            Assert.NotNull(result);
            Assert.Equal(2, result.TotalMedications);
            Assert.Equal(1, result.TotalPatients);
            Assert.Equal(1, result.PrescriptionsToday);
            Assert.Equal(1, result.LowStockCount);
            Assert.Single(result.LowStock);
            Assert.Equal("M1", result.LowStock.First().Nom);
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }
    }
}
