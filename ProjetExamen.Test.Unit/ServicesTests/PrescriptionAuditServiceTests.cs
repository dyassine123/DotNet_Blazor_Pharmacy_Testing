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
    public class PrescriptionAuditServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly PrescriptionAuditService _auditService;
        private readonly TestLogger _logger;
        private readonly ITestOutputHelper _output;

        public PrescriptionAuditServiceTests(ITestOutputHelper output)
        {
            _output = output;
            _logger = new TestLogger("PrescriptionAuditServiceTests", output);

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: $"PresAuditTestDb_{Guid.NewGuid()}")
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            _dbContext = new ApplicationDbContext(options);
            _auditService = new PrescriptionAuditService(_dbContext);
        }

        [Fact]
        public async Task AddAsync_ValidAudit_CreatesEntry()
        {
            // ARRANGE
            var dto = new PrescriptionAuditCreateDTO
            {
                PrescriptionId = 1,
                Action = "UPDATE",
                PharmacistId = 1,
                ChampsModifies = "{}"
            };

            // ACT
            await _auditService.AddAsync(dto);

            // ASSERT
            var saved = await _dbContext.PrescriptionAudits.FirstOrDefaultAsync();
            Assert.NotNull(saved);
            Assert.Equal("UPDATE", saved.Action);
            Assert.Equal(1, saved.PrescriptionId);
        }

        [Fact]
        public async Task GetByPrescriptionAsync_ReturnsOrderedHistory()
        {
            // ARRANGE
            _dbContext.PrescriptionAudits.AddRange(
                new PrescriptionAudit { PrescriptionId = 1, Action = "CREATE", ChampsModifies = "{}", CreatedAt = DateTime.UtcNow.AddHours(-2) },
                new PrescriptionAudit { PrescriptionId = 1, Action = "UPDATE", ChampsModifies = "{}", CreatedAt = DateTime.UtcNow.AddHours(-1) }
            );
            await _dbContext.SaveChangesAsync();

            // ACT
            var result = await _auditService.GetByPrescriptionAsync(1);

            // ASSERT
            Assert.Equal(2, result.Count());
            Assert.Equal("UPDATE", result.First().Action); // Most recent first
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }
    }
}
