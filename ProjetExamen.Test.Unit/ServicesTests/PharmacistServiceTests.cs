using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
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
    public class PharmacistServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<UserManager<IdentityUser>> _mockUserManager;
        private readonly PharmacistService _pharmacistService;
        private readonly TestLogger _logger;
        private readonly ITestOutputHelper _output;

        public PharmacistServiceTests(ITestOutputHelper output)
        {
            _output = output;
            _logger = new TestLogger("PharmacistServiceTests", output);

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: $"PharmacistTestDb_{Guid.NewGuid()}")
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            _dbContext = new ApplicationDbContext(options);
            _mockMapper = new Mock<IMapper>();

            var store = new Mock<IUserStore<IdentityUser>>();
            _mockUserManager = new Mock<UserManager<IdentityUser>>(store.Object, null, null, null, null, null, null, null, null);

            _pharmacistService = new PharmacistService(
                _dbContext,
                _mockUserManager.Object);
        }

        [Fact]
        public async Task CreateAsync_ValidPharmacist_Success()
        {
            // ARRANGE
            var createDto = new PharmacistCreateDTO
            {
                Nom = "Doe",
                Prenom = "John",
                Email = "john.doe@example.com",
                Password = "Password123!",
                Telephone = "123456789"
            };

            _mockUserManager.Setup(u => u.FindByEmailAsync(createDto.Email))
                .ReturnsAsync((IdentityUser)null);

            _mockUserManager.Setup(u => u.CreateAsync(It.IsAny<IdentityUser>(), createDto.Password))
                .ReturnsAsync(IdentityResult.Success);

            _mockUserManager.Setup(u => u.AddToRoleAsync(It.IsAny<IdentityUser>(), "PHARMACIST"))
                .ReturnsAsync(IdentityResult.Success);

            // ACT
            var result = await _pharmacistService.CreateAsync(createDto);

            // ASSERT
            Assert.NotNull(result);
            Assert.Equal("john.doe@example.com", result.Email);
            Assert.Equal("Doe", result.Nom);

            var savedPharmacist = await _dbContext.Pharmacists.FirstOrDefaultAsync(p => p.Nom == "Doe");
            Assert.NotNull(savedPharmacist);
        }

        [Fact]
        public async Task CreateAsync_ExistingEmail_ThrowsException()
        {
            // ARRANGE
            var createDto = new PharmacistCreateDTO { Email = "existing@example.com" };
            _mockUserManager.Setup(u => u.FindByEmailAsync(createDto.Email))
                .ReturnsAsync(new IdentityUser());

            // ACT & ASSERT
            await Assert.ThrowsAsync<InvalidOperationException>(() => _pharmacistService.CreateAsync(createDto));
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }
    }
}
