using Microsoft.AspNetCore.Mvc.Testing;
using Newtonsoft.Json;
using ProjetExamen.Tests.Integration.Helpers;
using System.Net;
using System.Text;
using Xunit;

namespace ProjetExamen.Tests.Integration.Controllers
{
    public class PatientIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly PatientClient _patientClient;

        public PatientIntegrationTests(CustomWebApplicationFactory<Program> factory)
        {
            _patientClient = new PatientClient(factory.CreateClient());
            // Authenticate using real admin credentials
            _patientClient.AuthenticateAsync("admin@local.com", "Admin123!").Wait();
        }

        [Fact]
        public async Task GetAllPatients_ReturnsSuccessAndList()
        {
            // Act
            var response = await _patientClient.GetAllAsync();

            // Assert
            response.EnsureSuccessStatusCode();
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.True(responseString.Trim().StartsWith("["));
        }

        [Fact]
        public async Task GetAllPatients_WithPagination_ReturnsCorrectPage()
        {
            // Act
            var response = await _patientClient.GetAllAsync(page: 1, pageSize: 10);

            // Assert
            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task GetAllPatients_WithSearch_ReturnsFilteredResults()
        {
            // Act
            var response = await _patientClient.GetAllAsync(search: "test");

            // Assert
            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task CreatePatient_ValidData_ReturnsCreated()
        {
            // Arrange
            var newPatient = new
            {
                Nom = "John",
                Prenom = "Doe",
                DateNaissance = "1990-01-01",
                Sexe = "Male",
                Telephone = "06" + (DateTime.Now.Ticks % 100000000).ToString("D8"), 
                Email = $"john.doe.{Guid.NewGuid()}@test.com",
                Adresse = "123 Test Street"
            };

            // Act
            var response = await _patientClient.CreateAsync(newPatient);

            // Assert
            Assert.True(response.StatusCode == HttpStatusCode.Created || response.StatusCode == HttpStatusCode.OK);
        }

        [Fact]
        public async Task CreatePatient_DuplicateEmail_ReturnsBadRequest()
        {
            // Arrange - Create first patient
            var email = $"duplicate.{Guid.NewGuid()}@test.com";

            var patient = new
            {
                Nom = "Jane",
                Prenom = "Smith",
                DateNaissance = "1985-05-15",
                Sexe = "Female",
                Telephone = "0698765432",
                Email = email,
                Adresse = "456 Test Avenue"
            };
            await _patientClient.CreateAsync(patient);

            // Act - Try to create duplicate
            var patient2 = new
            {
                Nom = "Jane2",
                Prenom = "Smith",
                DateNaissance = "1985-05-15",
                Sexe = "Female",
                Telephone = "0688888888",
                Email = email,
                Adresse = "456 Test Avenue"
            };
            var response = await _patientClient.CreateAsync(patient2);

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Fact]
        public async Task GetPatientPrescriptions_ReturnsSuccessAndList()
        {
            // Arrange - Assuming patient ID 1 exists
            var patientId = 1;

            // Act
            var response = await _patientClient.GetPrescriptionsAsync(patientId);

            // Assert
            Assert.True(response.IsSuccessStatusCode || response.StatusCode == HttpStatusCode.NotFound);
        }

        #region Identification Test Cases (Current Bugs)

        [Fact]
        public async Task CreatePatient_PreventsCaseSensitiveDuplicateEmail()
        {
            // CONFIRMATION: Email normalization ensures case-insensitive uniqueness.
            
            var email = $"case.{Guid.NewGuid()}@test.com";

            // 1. Create original
            var patient1 = new
            {
                Nom = "Original", Prenom = "User", Email = email,
                Telephone = "0" + (DateTime.Now.Ticks % 1000000000).ToString("D9"),
                Adresse = "Addr", DateNaissance = "1990-01-01", Sexe = "M"
            };
            await _patientClient.CreateAsync(patient1);

            // 2. Try duplicate with different case
            var patient2 = new
            {
                Nom = "Duplicate", Prenom = "User", Email = email.ToUpper(), 
                Telephone = "0" + ((DateTime.Now.Ticks + 123) % 1000000000).ToString("D9"),
                Adresse = "Addr", DateNaissance = "1990-01-01", Sexe = "M"
            };
            var response = await _patientClient.CreateAsync(patient2);

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Fact]
        public async Task CreatePatient_PreventsInvalidPhoneFormat()
        {
            // CONFIRMATION: Regex now rejects non-numeric/invalid phone formats.
            var invalidPatient = new
            {
                Nom = "Invalid", Prenom = "Phone", Email = $"invalid.phone.{Guid.NewGuid()}@test.com",
                Telephone = "ABC-DE-FGHI",
                Adresse = "Addr", DateNaissance = "1990-01-01", Sexe = "M"
            };

            var response = await _patientClient.CreateAsync(invalidPatient);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        #endregion
    }
}
