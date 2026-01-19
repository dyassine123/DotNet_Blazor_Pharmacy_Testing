using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using ProjetExamen.Data;
using ProjetExamen.DTOs;
using ProjetExamen.Models;
using ProjetExamen.Services;
using ProjetExamen.Tests.Unit.Helpers;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Xunit;
using Xunit.Abstractions;

namespace ProjetExamen.Tests.Unit.ServicesTests
{
    public class AuthServiceTests : IDisposable
    {
        private readonly Mock<UserManager<IdentityUser>> _mockUserManager;
        private readonly Mock<IConfiguration> _mockConfig;
        private readonly AuthService _authService;
        private readonly TraceabilityHelper _traceability;
        private readonly ScreenshotHelper _screenshotHelper;
        private readonly TestLogger _logger;
        private readonly ITestOutputHelper _output;
        private readonly List<Pharmacist> _mockPharmacists;

        public AuthServiceTests(ITestOutputHelper output)
        {
            _output = output;
            _logger = new TestLogger("AuthServiceTests", output);
            _traceability = new TraceabilityHelper(output);
            _screenshotHelper = new ScreenshotHelper();

            // Configurer UserManager mock
            var store = new Mock<IUserStore<IdentityUser>>();
            _mockUserManager = new Mock<UserManager<IdentityUser>>(
                store.Object, null, null, null, null, null, null, null, null);

            // Configuration JWT
            _mockConfig = new Mock<IConfiguration>();
            _mockConfig.Setup(c => c["Jwt:Key"]).Returns("TestSecretKey123456789012345678901234567890");
            _mockConfig.Setup(c => c["Jwt:Issuer"]).Returns("TestIssuer");
            _mockConfig.Setup(c => c["Jwt:Audience"]).Returns("TestAudience");
            _mockConfig.Setup(c => c["Jwt:ExpiryHours"]).Returns("6");

            // Créer une liste mock pour les pharmaciens
            _mockPharmacists = new List<Pharmacist>();

            // Créer un DbContext mock SANS utiliser le proxy Moq pour éviter l'erreur
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: $"AuthTestDb_{Guid.NewGuid()}")
                .Options;

            var mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            var dbContext = new ApplicationDbContext(options);

            _authService = new AuthService(_mockUserManager.Object, dbContext, _mockConfig.Object);

            _logger.Log("✅ AuthServiceTests initialisé avec succès");
        }

        [Fact]
        [Trait("Category", "Unit")]
        [Trait("Requirement", "RM-AUTH-01")]
        [Trait("Requirement", "RM-AUTH-02")]
        public async Task LoginAsync_ValidCredentials_ReturnsToken()
        {
            // ARRANGE
            string testId = "TC-AUTH-001";
            string testName = "Login avec credentials valides";
            string[] requirements = { "RM-AUTH-01", "RM-AUTH-02" };

            _traceability.RecordTest(testId, testName, requirements, "Unit", "High", new
            {
                Description = "Test de login avec email et mot de passe valides",
                Expected = "Retourne un token JWT valide"
            });

            var loginDto = new LoginDTO
            {
                Email = "pharmacien@test.com",
                Password = "Password123!"
            };

            var user = new IdentityUser
            {
                Id = "user-123",
                Email = "pharmacien@test.com",
                UserName = "pharmacien@test.com"
            };

            // Setup mocks
            _mockUserManager.Setup(m => m.FindByEmailAsync(loginDto.Email))
                .ReturnsAsync(user);
            _mockUserManager.Setup(m => m.CheckPasswordAsync(user, loginDto.Password))
                .ReturnsAsync(true);
            _mockUserManager.Setup(m => m.GetRolesAsync(user))
                .ReturnsAsync(new List<string> { "PHARMACIST" });

            _logger.LogTestData("LoginDTO", loginDto);

            try
            {
                // ACT
                _logger.Log("▶ Exécution de LoginAsync...");
                var result = await _authService.LoginAsync(loginDto);

                // ASSERT
                _logger.Log("🔍 Vérification des assertions...");

                Assert.NotNull(result);
                Assert.NotNull(result.Token);
                Assert.Equal("pharmacien@test.com", result.Email);
                Assert.Contains("PHARMACIST", result.Roles);

                // Vérifier que le token est un JWT valide
                var handler = new JwtSecurityTokenHandler();
                Assert.True(handler.CanReadToken(result.Token));

                // SUCCESS - Capturer le succès
                _logger.LogSuccess("Login réussi avec token valide");
                var screenshotPath = _screenshotHelper.CaptureSuccess(
                    testName,
                    new
                    {
                        TokenLength = result.Token.Length,
                        result.Email,
                        Roles = string.Join(", ", result.Roles)
                    },
                    loginDto);

                _traceability.UpdateTestResult(testId, "SUCCESS", screenshotPath, new
                {
                    TokenGenerated = true,
                    Email = result.Email,
                    Roles = result.Roles
                });

                _output.WriteLine($"✅ {testName} - PASSED");
                _output.WriteLine($"   Token généré: {result.Token.Length} caractères");
                _output.WriteLine($"   Email: {result.Email}");
                _output.WriteLine($"   Rôles: {string.Join(", ", result.Roles)}");
                _output.WriteLine($"   Screenshot: {screenshotPath}");
            }
            catch (Exception ex)
            {
                // FAILURE - Capturer l'échec
                _logger.LogException(ex, "LoginAsync_ValidCredentials_ReturnsToken");
                var screenshotPath = _screenshotHelper.CaptureFailure(testName, ex, loginDto);

                _traceability.UpdateTestResult(testId, "FAILURE", screenshotPath, null, ex);

                _output.WriteLine($"❌ {testName} - FAILED");
                _output.WriteLine($"   Error: {ex.Message}");
                _output.WriteLine($"   Screenshot: {screenshotPath}");

                throw;
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        [Trait("Requirement", "RM-AUTH-01")]
        public async Task LoginAsync_InvalidPassword_ReturnsNull()
        {
            // ARRANGE
            string testId = "TC-AUTH-002";
            string testName = "Login avec mot de passe invalide";
            string[] requirements = { "RM-AUTH-01" };

            _traceability.RecordTest(testId, testName, requirements, "Unit", "High", new
            {
                Description = "Test de login avec mot de passe incorrect",
                Expected = "Retourne null"
            });

            var loginDto = new LoginDTO
            {
                Email = "pharmacien@test.com",
                Password = "WrongPassword123"
            };

            var user = new IdentityUser
            {
                Id = "user-123",
                Email = "pharmacien@test.com"
            };

            _mockUserManager.Setup(m => m.FindByEmailAsync(loginDto.Email))
                .ReturnsAsync(user);
            _mockUserManager.Setup(m => m.CheckPasswordAsync(user, loginDto.Password))
                .ReturnsAsync(false);

            _logger.LogTestData("LoginDTO (mot de passe invalide)", loginDto);

            try
            {
                // ACT
                _logger.Log("▶ Tentative de login avec mot de passe invalide...");
                var result = await _authService.LoginAsync(loginDto);

                // ASSERT
                _logger.Log("🔍 Vérification que le résultat est null...");
                Assert.Null(result);

                // SUCCESS - Capturer le succès (test négatif réussi)
                _logger.LogSuccess("Login échoué comme attendu (retour null)");
                var screenshotPath = _screenshotHelper.CaptureSuccess(
                    testName,
                    new { Result = "null (comme attendu)" },
                    loginDto);

                _traceability.UpdateTestResult(testId, "SUCCESS", screenshotPath, result);

                _output.WriteLine($"✅ {testName} - PASSED");
                _output.WriteLine($"   Résultat: {result} (attendu: null)");
                _output.WriteLine($"   Screenshot: {screenshotPath}");
            }
            catch (Exception ex)
            {
                // FAILURE
                _logger.LogException(ex, testName);
                var screenshotPath = _screenshotHelper.CaptureFailure(testName, ex, loginDto);

                _traceability.UpdateTestResult(testId, "FAILURE", screenshotPath, null, ex);

                _output.WriteLine($"❌ {testName} - FAILED");
                _output.WriteLine($"   Error: {ex.Message}");

                throw;
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        [Trait("Requirement", "RM-AUTH-01")]
        [Trait("Requirement", "RM-AUTH-02")]
        public async Task RegisterAsync_DuplicateEmail_ThrowsException()
        {
            // ARRANGE
            string testId = "TC-AUTH-003";
            string testName = "Register avec email déjà existant";
            string[] requirements = { "RM-AUTH-01", "RM-AUTH-02" };

            _traceability.RecordTest(testId, testName, requirements, "Unit", "High", new
            {
                Description = "Test d'inscription avec email déjà utilisé",
                Expected = "Lève InvalidOperationException"
            });

            var registerDto = new RegisterPharmacistDTO
            {
                Email = "existing@test.com",
                Password = "Password123!",
                Nom = "Dupont",
                Prenom = "Jean",
                Telephone = "0123456789"
            };

            var existingUser = new IdentityUser
            {
                Id = "existing-123",
                Email = "existing@test.com",
                UserName = "existing@test.com"
            };

            _mockUserManager.Setup(m => m.FindByEmailAsync(registerDto.Email))
                .ReturnsAsync(existingUser);

            _logger.LogTestData("RegisterDTO (email dupliqué)", registerDto);
            _logger.LogRequirement("RM-AUTH-01", "Email obligatoire et format valide");
            _logger.LogRequirement("RM-AUTH-02", "Mot de passe ≥ 8 caractères");

            try
            {
                // ACT & ASSERT
                _logger.Log("▶ Tentative d'inscription avec email existant...");
                var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                    () => _authService.RegisterAsync(registerDto));

                _logger.Log("🔍 Vérification du message d'erreur...");
                Assert.Contains("Email déjà utilisé", exception.Message);

                // SUCCESS - Capturer le succès (exception attendue)
                _logger.LogSuccess("Exception levée comme attendu");
                var screenshotPath = _screenshotHelper.CaptureSuccess(
                    testName,
                    new { ExceptionMessage = exception.Message },
                    registerDto);

                _traceability.UpdateTestResult(testId, "SUCCESS", screenshotPath, exception.Message);

                _output.WriteLine($"✅ {testName} - PASSED");
                _output.WriteLine($"   Exception: {exception.Message}");
                _output.WriteLine($"   Screenshot: {screenshotPath}");
            }
            catch (Exception ex)
            {
                // FAILURE
                _logger.LogException(ex, testName);
                var screenshotPath = _screenshotHelper.CaptureFailure(testName, ex, registerDto);

                _traceability.UpdateTestResult(testId, "FAILURE", screenshotPath, null, ex);

                _output.WriteLine($"❌ {testName} - FAILED");
                _output.WriteLine($"   Error: {ex.Message}");

                throw;
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        [Trait("Requirement", "RM-AUTH-02")]
        public async Task RegisterAsync_WeakPassword_ThrowsException()
        {
            // ARRANGE
            string testId = "TC-AUTH-004";
            string testName = "Register avec mot de passe faible";
            string[] requirements = { "RM-AUTH-02" };

            _traceability.RecordTest(testId, testName, requirements, "Unit", "Medium", new
            {
                Description = "Test d'inscription avec mot de passe faible",
                Expected = "Lève InvalidOperationException"
            });

            var registerDto = new RegisterPharmacistDTO
            {
                Email = $"test.{Guid.NewGuid()}@test.com",
                Password = "123", // Too short
                Nom = "Test",
                Prenom = "User",
                Telephone = "0123456789"
            };

            _mockUserManager.Setup(m => m.FindByEmailAsync(registerDto.Email))
                .ReturnsAsync((IdentityUser)null);

            var identityErrors = new List<IdentityError>
            {
                new IdentityError { Code = "PasswordTooShort", Description = "Password must be at least 8 characters." },
                new IdentityError { Code = "PasswordRequiresNonAlphanumeric", Description = "Password requires a non-alphanumeric character." }
            };

            _mockUserManager.Setup(m => m.CreateAsync(It.IsAny<IdentityUser>(), registerDto.Password))
                .ReturnsAsync(IdentityResult.Failed(identityErrors.ToArray()));

            _logger.LogTestData("RegisterDTO (mot de passe faible)", new
            {
                registerDto.Email,
                PasswordLength = registerDto.Password.Length
            });

            try
            {
                // ACT & ASSERT
                _logger.Log("▶ Tentative d'inscription avec mot de passe faible...");
                var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                    () => _authService.RegisterAsync(registerDto));

                _logger.Log("🔍 Vérification du message d'erreur...");
                Assert.Contains("Impossible de créer l'utilisateur", exception.Message);
                Assert.Contains("Password", exception.Message);

                // SUCCESS
                _logger.LogSuccess("Exception levée comme attendu pour mot de passe faible");
                var screenshotPath = _screenshotHelper.CaptureSuccess(
                    testName,
                    new { ExceptionMessage = exception.Message.Substring(0, 100) + "..." },
                    new { registerDto.Email, PasswordLength = registerDto.Password.Length });

                _traceability.UpdateTestResult(testId, "SUCCESS", screenshotPath, exception.Message);

                _output.WriteLine($"✅ {testName} - PASSED");
                _output.WriteLine($"   Exception: {exception.Message.Substring(0, 100)}...");
            }
            catch (Exception ex)
            {
                // FAILURE
                _logger.LogException(ex, testName);
                var screenshotPath = _screenshotHelper.CaptureFailure(testName, ex, registerDto);

                _traceability.UpdateTestResult(testId, "FAILURE", screenshotPath, null, ex);

                _output.WriteLine($"❌ {testName} - FAILED");
                _output.WriteLine($"   Error: {ex.Message}");

                throw;
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        [Trait("Requirement", "RM-AUTH-04")]
        public async Task LoginAsync_AdminRole_ReturnsAdminToken()
        {
            // ARRANGE
            string testId = "TC-AUTH-005";
            string testName = "Login avec rôle ADMIN";
            string[] requirements = { "RM-AUTH-04" };

            _traceability.RecordTest(testId, testName, requirements, "Unit", "High", new
            {
                Description = "Test de login avec utilisateur ayant rôle ADMIN",
                Expected = "Token avec claim de rôle ADMIN"
            });

            var loginDto = new LoginDTO
            {
                Email = "admin@test.com",
                Password = "AdminPassword123!"
            };

            var user = new IdentityUser
            {
                Id = "admin-123",
                Email = "admin@test.com",
                UserName = "admin@test.com"
            };

            _mockUserManager.Setup(m => m.FindByEmailAsync(loginDto.Email))
                .ReturnsAsync(user);
            _mockUserManager.Setup(m => m.CheckPasswordAsync(user, loginDto.Password))
                .ReturnsAsync(true);
            _mockUserManager.Setup(m => m.GetRolesAsync(user))
                .ReturnsAsync(new List<string> { "ADMIN", "PHARMACIST" });

            // Mock AddClaimAsync
            _mockUserManager.Setup(m => m.AddClaimAsync(user, It.IsAny<Claim>()))
                .ReturnsAsync(IdentityResult.Success);

            _logger.LogRequirement("RM-AUTH-04", "Pharmacien ≠ Administrateur (droits distincts)");
            _logger.LogTestData("LoginDTO (admin)", loginDto);

            try
            {
                // ACT
                _logger.Log("▶ Login avec rôle ADMIN...");
                var result = await _authService.LoginAsync(loginDto);

                // ASSERT
                Assert.NotNull(result);
                Assert.Contains("ADMIN", result.Roles);
                Assert.Contains("PHARMACIST", result.Roles);

                // Vérifier que le token contient les rôles
                var handler = new JwtSecurityTokenHandler();
                var token = handler.ReadJwtToken(result.Token);

                var roleClaims = token.Claims
                    .Where(c => c.Type == ClaimTypes.Role ||
                                c.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role" ||
                                c.Type == "role")
                    .Select(c => c.Value)
                    .ToList();

                Assert.Contains("ADMIN", roleClaims);
                Assert.Contains("PHARMACIST", roleClaims);

                // SUCCESS
                _logger.LogSuccess("Login admin réussi avec rôles multiples");
                var screenshotPath = _screenshotHelper.CaptureSuccess(
                    testName,
                    new
                    {
                        result.Email,
                        Roles = string.Join(", ", result.Roles),
                        TokenClaims = roleClaims.Count
                    },
                    loginDto);

                _traceability.UpdateTestResult(testId, "SUCCESS", screenshotPath, new
                {
                    Roles = result.Roles,
                    TokenValid = handler.CanReadToken(result.Token)
                });

                _output.WriteLine($"✅ {testName} - PASSED");
                _output.WriteLine($"   Rôles: {string.Join(", ", result.Roles)}");
                _output.WriteLine($"   Claims rôles dans token: {roleClaims.Count}");
            }
            catch (Exception ex)
            {
                // FAILURE
                _logger.LogException(ex, testName);
                var screenshotPath = _screenshotHelper.CaptureFailure(testName, ex, loginDto);

                _traceability.UpdateTestResult(testId, "FAILURE", screenshotPath, null, ex);

                _output.WriteLine($"❌ {testName} - FAILED");
                _output.WriteLine($"   Error: {ex.Message}");
                _output.WriteLine($"   StackTrace: {ex.StackTrace}");

                throw;
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        [Trait("Requirement", "RM-AUTH-03")]
        public async Task LoginAsync_NonExistentUser_ReturnsNull()
        {
            // ARRANGE
            string testId = "TC-AUTH-006";
            string testName = "Login avec utilisateur inexistant";
            string[] requirements = { "RM-AUTH-03" };

            _traceability.RecordTest(testId, testName, requirements, "Unit", "High", new
            {
                Description = "Test de login avec email qui n'existe pas",
                Expected = "Retourne null"
            });

            var loginDto = new LoginDTO
            {
                Email = "nonexistent@test.com",
                Password = "SomePassword123!"
            };

            _mockUserManager.Setup(m => m.FindByEmailAsync(loginDto.Email))
                .ReturnsAsync((IdentityUser)null);

            _logger.LogTestData("LoginDTO (utilisateur inexistant)", loginDto);

            try
            {
                // ACT
                _logger.Log("▶ Tentative de login avec utilisateur inexistant...");
                var result = await _authService.LoginAsync(loginDto);

                // ASSERT
                Assert.Null(result);

                // SUCCESS
                _logger.LogSuccess("Login échoué comme attendu pour utilisateur inexistant");
                var screenshotPath = _screenshotHelper.CaptureSuccess(
                    testName,
                    new { Result = "null (comme attendu)" },
                    loginDto);

                _traceability.UpdateTestResult(testId, "SUCCESS", screenshotPath, result);

                _output.WriteLine($"✅ {testName} - PASSED");
                _output.WriteLine($"   Résultat: {result} (attendu: null)");
            }
            catch (Exception ex)
            {
                // FAILURE
                _logger.LogException(ex, testName);
                var screenshotPath = _screenshotHelper.CaptureFailure(testName, ex, loginDto);

                _traceability.UpdateTestResult(testId, "FAILURE", screenshotPath, null, ex);

                _output.WriteLine($"❌ {testName} - FAILED");
                _output.WriteLine($"   Error: {ex.Message}");

                throw;
            }
        }

        public void Dispose()
        {
            _logger?.Dispose();
            _traceability?.Dispose();

            // Générer un rapport de synthèse
            GenerateTestSummary();
        }

        private void GenerateTestSummary()
        {
            try
            {
                var summaryPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "..", "TestResults",
                    $"AuthServiceTests_Summary_{DateTime.Now:yyyyMMdd_HHmmss}.md");

                var summary = new StringBuilder();
                summary.AppendLine("# 📊 Rapport de Tests - AuthService");
                summary.AppendLine($"## Généré le: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                summary.AppendLine();
                summary.AppendLine("## 🎯 Résumé d'exécution");
                summary.AppendLine("- **Classe testée**: AuthService");
                summary.AppendLine("- **Type**: Tests unitaires avec Moq");
                summary.AppendLine("- **Base de données**: InMemory (pour isolation)");
                summary.AppendLine();
                summary.AppendLine("## ✅ Exigences couvertes");
                summary.AppendLine("| ID | Description | Tests |");
                summary.AppendLine("|----|-------------|-------|");
                summary.AppendLine("| RM-AUTH-01 | Email obligatoire et valide | TC-AUTH-001, TC-AUTH-002, TC-AUTH-003 |");
                summary.AppendLine("| RM-AUTH-02 | Mot de passe ≥ 8 caractères | TC-AUTH-001, TC-AUTH-003, TC-AUTH-004 |");
                summary.AppendLine("| RM-AUTH-03 | Accès interdit sans auth | TC-AUTH-006 |");
                summary.AppendLine("| RM-AUTH-04 | Rôles distincts | TC-AUTH-005 |");
                summary.AppendLine();
                summary.AppendLine("## 🔧 Configuration technique");
                summary.AppendLine("- **Framework de test**: xUnit 2.6.1");
                summary.AppendLine("- **Mocking**: Moq 4.20.70");
                summary.AppendLine("- **Base de données test**: EntityFrameworkCore.InMemory");
                summary.AppendLine("- **Authentification**: Identity avec JWT");
                summary.AppendLine();
                summary.AppendLine("## 📁 Artifacts générés");
                summary.AppendLine("- Captures d'écran des états de test");
                summary.AppendLine("- Logs détaillés de chaque exécution");
                summary.AppendLine("- Matrice de traçabilité HTML/JSON");
                summary.AppendLine("- Rapports de synthèse");

                // Créer le dossier si nécessaire
                var directory = Path.GetDirectoryName(summaryPath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.WriteAllText(summaryPath, summary.ToString());
                _output?.WriteLine($"📋 Rapport de synthèse généré: {summaryPath}");
            }
            catch (Exception ex)
            {
                _output?.WriteLine($"⚠ Erreur génération rapport: {ex.Message}");
            }
        }
    }
}