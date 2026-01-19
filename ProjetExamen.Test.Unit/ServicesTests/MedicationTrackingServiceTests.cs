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
    public class MedicationTrackingServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly Mock<IAuditService> _mockAuditService;
        private readonly MedicationTrackingService _trackingService;
        private readonly TestLogger _logger;
        private readonly ITestOutputHelper _output;

        public MedicationTrackingServiceTests(ITestOutputHelper output)
        {
            _output = output;
            _logger = new TestLogger("MedicationTrackingServiceTests", output);

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: $"MedTrackingTestDb_{Guid.NewGuid()}")
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            _dbContext = new ApplicationDbContext(options);
            _mockAuditService = new Mock<IAuditService>();

            _trackingService = new MedicationTrackingService(
                _dbContext,
                _mockAuditService.Object);
        }

        [Fact]
        public async Task CreateAsync_ValidTracking_Success()
        {
            // ARRANGE
            var createDto = new MedicationTrackingCreateDTO
            {
                PatientId = 1,
                MedicationId = 1,
                DateDebut = DateTime.UtcNow,
                Statut = "Active",
                Remarques = "Initial tracking"
            };

            // ACT
            var result = await _trackingService.CreateAsync(createDto);

            // ASSERT
            Assert.NotNull(result);
            Assert.Equal("Active", result.Statut);
            
            var savedTracking = await _dbContext.MedicationTrackings.FindAsync(result.MedicationTrackingId);
            Assert.NotNull(savedTracking);
            _mockAuditService.Verify(a => a.LogAsync("MedicationTrackings", "Create", It.IsAny<MedicationTracking>()), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ValidUpdate_Success()
        {
            // ARRANGE
            var tracking = new MedicationTracking
            {
                PatientId = 1,
                MedicationId = 1,
                DateDebut = DateTime.UtcNow,
                Statut = "Active"
            };
            _dbContext.MedicationTrackings.Add(tracking);
            await _dbContext.SaveChangesAsync();

            var updateDto = new MedicationTrackingUpdateDTO
            {
                Statut = "Completed",
                Remarques = "Finished"
            };

            // ACT
            var result = await _trackingService.UpdateAsync(tracking.MedicationTrackingId, updateDto);

            // ASSERT
            Assert.True(result);
            var updatedTracking = await _dbContext.MedicationTrackings.FindAsync(tracking.MedicationTrackingId);
            Assert.Equal("Completed", updatedTracking.Statut);
            Assert.Equal("Finished", updatedTracking.Remarques);
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }
    }
}
