using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Moq;
using ProjetExamen.Data;
using ProjetExamen.Models;
using ProjetExamen.Services; // Ensure this is using Services namespace for AuditService
using ProjetExamen.Tests.Unit.Helpers; // Ensure Helpers namespace is correct
using System.Security.Claims;
using Xunit;
using Xunit.Abstractions;

namespace ProjetExamen.Tests.Unit.ServicesTests
{
    public class AuditServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly Mock<IHttpContextAccessor> _mockHttpContext;
        private readonly AuditService _auditService;
        private readonly TestLogger _logger;
        private readonly ITestOutputHelper _output;

        public AuditServiceTests(ITestOutputHelper output)
        {
            _output = output;
            _logger = new TestLogger("AuditServiceTests", output);

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: $"AuditTestDb_{Guid.NewGuid()}")
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            _mockHttpContext = new Mock<IHttpContextAccessor>();
            _dbContext = new ApplicationDbContext(options);

            _auditService = new AuditService(_dbContext, _mockHttpContext.Object);
        }

        [Fact]
        public async Task LogAsync_ValidAction_CreatesLog()
        {
            // ARRANGE
            var userId = "user1";
            var claims = new List<Claim> { new Claim(ClaimTypes.NameIdentifier, userId) };
            var identity = new ClaimsIdentity(claims, "Test");
            var principal = new ClaimsPrincipal(identity);
            _mockHttpContext.Setup(h => h.HttpContext).Returns(new DefaultHttpContext { User = principal });

            var pharmacist = new Pharmacist { PharmacistId = 1, UserId = userId, Nom = "Doe", Prenom = "John", Telephone = "00000000" };
            _dbContext.Pharmacists.Add(pharmacist);
            await _dbContext.SaveChangesAsync();

            var entity = new { Id = 1, Value = "Test" };

            // ACT
            await _auditService.LogAsync("TestTable", "Create", entity);

            // ASSERT
            var logs = await _dbContext.AuditLogs.ToListAsync();
            Assert.Single(logs);
            Assert.Equal("TestTable", logs[0].TableName);
            Assert.Equal("Create", logs[0].Action);
            Assert.Equal(1, logs[0].PharmacistId);
            Assert.Equal("Doe John", logs[0].PharmacistName);
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }
    }
}
