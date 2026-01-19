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
    public class PatientServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<IAuditService> _mockAuditService;
        private readonly PatientService _patientService;
        private readonly TestLogger _logger;
        private readonly ITestOutputHelper _output;

        public PatientServiceTests(ITestOutputHelper output)
        {
            _output = output;
            _logger = new TestLogger("PatientServiceTests", output);

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: $"PatientTestDb_{Guid.NewGuid()}")
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            var mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _dbContext = new ApplicationDbContext(options);

            _mockMapper = new Mock<IMapper>();
            _mockAuditService = new Mock<IAuditService>();

            _patientService = new PatientService(
                _dbContext,
                _mockMapper.Object,
                _mockAuditService.Object);
        }

        [Fact]
        public async Task CreateAsync_DuplicateEmail_ThrowsException()
        {
            // ARRANGE
            var existingPatient = new Patient { PatientId = 1, Email = "test@example.com", Telephone = "0123456789", Nom = "Existing", Prenom = "Patient", Sexe = "M", Adresse = "Test Address" };
            _dbContext.Patients.Add(existingPatient);
            await _dbContext.SaveChangesAsync();

            var createDto = new PatientCreateDTO { Email = "test@example.com", Telephone = "0987654321" };

            // ACT & ASSERT
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _patientService.CreateAsync(createDto));
            Assert.Contains("email existe déjà", ex.Message);
        }

        [Fact]
        public async Task CreateAsync_DuplicatePhone_ThrowsException()
        {
            // ARRANGE
            var existingPatient = new Patient { PatientId = 1, Email = "test1@example.com", Telephone = "0123456789", Nom = "Existing", Prenom = "Patient", Sexe = "F", Adresse = "Test Address" };
            _dbContext.Patients.Add(existingPatient);
            await _dbContext.SaveChangesAsync();

            var createDto = new PatientCreateDTO { Email = "test2@example.com", Telephone = "0123456789" };

            // ACT & ASSERT
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _patientService.CreateAsync(createDto));
            Assert.Contains("téléphone existe déjà", ex.Message);
        }

        [Fact]
        public async Task CreateAsync_ValidPatient_Success()
        {
            // ARRANGE
            var createDto = new PatientCreateDTO { Email = "new@example.com", Telephone = "0987654321", Nom = "Doe", Prenom = "John" };
            var patient = new Patient { PatientId = 2, Email = "new@example.com", Telephone = "0987654321", Nom = "Doe", Prenom = "John", Sexe = "M", Adresse = "New Address" };
            var patientDto = new PatientDTO { PatientId = 2, Email = "new@example.com" };

            _mockMapper.Setup(m => m.Map<Patient>(createDto)).Returns(patient);
            _mockMapper.Setup(m => m.Map<PatientDTO>(patient)).Returns(patientDto);

            // ACT
            var result = await _patientService.CreateAsync(createDto);

            // ASSERT
            Assert.NotNull(result);
            Assert.Equal("new@example.com", result.Email);
            _mockAuditService.Verify(a => a.LogAsync("Patients", "Create", It.IsAny<Patient>()), Times.Once);
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }
    }
}
