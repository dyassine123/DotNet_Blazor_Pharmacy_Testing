using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Moq;
using ProjetExamen.Data;
using ProjetExamen.DTOs;
using ProjetExamen.Models;
using ProjetExamen.Services;
using ProjetExamen.Tests.Unit.Helpers;
using Xunit;
using Xunit.Abstractions;

namespace ProjetExamen.Tests.Unit.ServicesTests
{
    public class MedicationServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<IAuditService> _mockAuditService;
        private readonly MedicationService _medicationService;
        private readonly TestLogger _logger;
        private readonly ITestOutputHelper _output;

        public MedicationServiceTests(ITestOutputHelper output)
        {
            _output = output;
            _logger = new TestLogger("MedicationServiceTests", output);

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: $"MedicationTestDb_{Guid.NewGuid()}")
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            var mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _dbContext = new ApplicationDbContext(options);

            _mockMapper = new Mock<IMapper>();
            _mockAuditService = new Mock<IAuditService>();

            _medicationService = new MedicationService(
                _dbContext,
                _mockMapper.Object,
                _mockAuditService.Object);
        }

        [Fact]
        public async Task CreateAsync_ValidMedication_Success()
        {
            // ARRANGE
            var createDto = new MedicationCreateDTO
            {
                Nom = "Aspirine",
                Stock = 100,
                DateExpiration = DateTime.UtcNow.AddYears(1)
            };

            var medication = new Medication
            {
                MedicationId = 1,
                Nom = "Aspirine",
                Stock = 100,
                NomGenerique = "Aspirine",
                Fabricant = "Bayer",
                Forme = "Comprimé",
                Dosage = "500mg",
                UnitéDosage = "mg",
                ClasseTherapeutique = "Antalgique",
                Description = "Douleurs"
            };

            var medDto = new MedicationDTO { MedicationId = 1, Nom = "Aspirine", Stock = 100 };

            _mockMapper.Setup(m => m.Map<Medication>(createDto)).Returns(medication);
            _mockMapper.Setup(m => m.Map<MedicationDTO>(medication)).Returns(medDto);

            // ACT
            var result = await _medicationService.CreateAsync(createDto);

            // ASSERT
            Assert.NotNull(result);
            Assert.Equal("Aspirine", result.Nom);
            Assert.Equal(100, result.Stock);

            _mockAuditService.Verify(a => a.LogAsync("Medications", "Create", It.IsAny<Medication>()), Times.Once);
        }

        [Fact]
        public async Task AddStockAsync_ValidQuantity_UpdatesStockAndLogTransaction()
        {
            // ARRANGE
            var med = new Medication
            {
                MedicationId = 2,
                Nom = "Doliprane",
                Stock = 50,
                NomGenerique = "Paracetamol",
                Fabricant = "Sanofi",
                Forme = "Comprimé",
                Dosage = "500mg",
                UnitéDosage = "mg",
                ClasseTherapeutique = "Antalgique",
                Description = "Douleurs"
            };
            _dbContext.Medications.Add(med);
            await _dbContext.SaveChangesAsync();

            var updateStockDto = new UpdateStockDTO { Quantity = 20, Notes = "Reassort" };

            // ACT
            var result = await _medicationService.AddStockAsync(2, updateStockDto);

            // ASSERT
            Assert.True(result);
            var updatedMed = await _dbContext.Medications.FindAsync(2);
            Assert.Equal(70, updatedMed.Stock);

            var transaction = await _dbContext.StockTransactions.FirstOrDefaultAsync(t => t.MedicationId == 2);
            Assert.NotNull(transaction);
            Assert.Equal(20, transaction.QuantityChanged);
            Assert.Equal("ADD", transaction.Type);
        }

        [Fact]
        public async Task RemoveStockAsync_InsufficientStock_ReturnsFalse()
        {
             // ARRANGE
            var med = new Medication
            {
                MedicationId = 3,
                Nom = "Doliprane",
                Stock = 10,
                NomGenerique = "Paracetamol",
                Fabricant = "Sanofi",
                Forme = "Comprimé",
                Dosage = "500mg",
                UnitéDosage = "mg",
                ClasseTherapeutique = "Antalgique",
                Description = "Douleurs"
            };
            _dbContext.Medications.Add(med);
            await _dbContext.SaveChangesAsync();

            var updateStockDto = new UpdateStockDTO { Quantity = 20, Notes = "Perte" };

            // ACT & ASSERT
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _medicationService.RemoveStockAsync(3, updateStockDto));
            Assert.Equal("Stock insuffisant.", ex.Message);
            
            var updatedMed = await _dbContext.Medications.FindAsync(3);
            Assert.Equal(10, updatedMed.Stock); // Stock inchangé
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }
    }
}
