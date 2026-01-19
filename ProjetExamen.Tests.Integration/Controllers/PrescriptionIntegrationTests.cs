using Microsoft.AspNetCore.Mvc.Testing;
using Newtonsoft.Json;
using ProjetExamen.DTOs;
using ProjetExamen.Tests.Integration.Helpers;
using System.Net;
using System.Text;
using Xunit;

namespace ProjetExamen.Tests.Integration.Controllers
{
    public class PrescriptionIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly PrescriptionClient _prescriptionClient;
        private readonly MedicationClient _medicationClient;

        public PrescriptionIntegrationTests(CustomWebApplicationFactory<Program> factory)
        {
            var client = factory.CreateClient();
            _prescriptionClient = new PrescriptionClient(client);
            _medicationClient = new MedicationClient(client);

            // Authenticate using real admin credentials
            _prescriptionClient.AuthenticateAsync("admin@local.com", "Admin123!").Wait();
            _medicationClient.AuthenticateAsync("admin@local.com", "Admin123!").Wait();
        }

        [Fact]
        public async Task GetPrescriptions_ReturnsSuccessAndList()
        {
            // Act
            var response = await _prescriptionClient.GetAllAsync();

            // Assert
            response.EnsureSuccessStatusCode(); 
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.True(responseString.Trim().StartsWith("["), $"Expected JSON array but got: {responseString}");
        }

        [Fact]
        public async Task CreatePrescription_ValidData_ReturnsCreated()
        {
            // Arrange
            // 1. Get a patient and medication from seed or create them
            var patRes = await _prescriptionClient.GetAsync("/api/patients");
            var pats = JsonConvert.DeserializeObject<dynamic>(await patRes.Content.ReadAsStringAsync());
            int patId = (int)pats[0].patientId;

            var medRes = await _medicationClient.GetAllAsync();
            var meds = JsonConvert.DeserializeObject<dynamic>(await medRes.Content.ReadAsStringAsync());
            int medId = (int)meds[0].medicationId;

            var newPrescription = new 
            { 
               patientId = patId,
               dateExpiration = DateTime.UtcNow.AddDays(30),
               details = new[]
               {
                   new { medicationId = medId, quantite = 5, posologie = "1 morning", frequence = 1, duree = 7 }
               }
            };

            // Act
            var response = await _prescriptionClient.CreateAsync(newPrescription);

            // Assert
            Assert.True(response.IsSuccessStatusCode, $"Failed to create prescription: {await response.Content.ReadAsStringAsync()}");
        }

        #region Identification Test Cases (Current Bugs)

        [Fact]
        public async Task CreatePrescription_PreventsPastExpiration()
        {
            // CONFIRMATION: System now rejects prescriptions with past expiration dates.
            var patRes = await _prescriptionClient.GetAsync("/api/patients");
            var pats = JsonConvert.DeserializeObject<dynamic>(await patRes.Content.ReadAsStringAsync());
            int patId = (int)pats[0].patientId;

            var medRes = await _medicationClient.GetAllAsync();
            var meds = JsonConvert.DeserializeObject<dynamic>(await medRes.Content.ReadAsStringAsync());
            int medId = (int)meds[0].medicationId;

            var pastPrescription = new
            {
                patientId = patId,
                dateExpiration = DateTime.UtcNow.AddDays(-10),
                details = new[] { new { medicationId = medId, quantite = 1, posologie = "Test", frequence = 1, duree = 1 } }
            };

            var response = await _prescriptionClient.CreateAsync(pastPrescription);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task UpdatePrescription_PreventsPatientHijacking()
        {
            // CONFIRMATION: Successfully prevents changing PatientId on an existing prescription.
            
            // 1. SETUP - Get valid IDs
            var patRes = await _prescriptionClient.GetAsync("/api/patients");
            var pats = JsonConvert.DeserializeObject<dynamic>(await patRes.Content.ReadAsStringAsync());
            int patId = (int)pats[0].patientId;

            var medRes = await _medicationClient.GetAllAsync();
            var meds = JsonConvert.DeserializeObject<dynamic>(await medRes.Content.ReadAsStringAsync());
            int medId = (int)meds[0].medicationId;

            var prescription = new
            {
                patientId = patId,
                dateExpiration = DateTime.UtcNow.AddDays(30),
                details = new[] { new { medicationId = medId, quantite = 1, posologie = "X", frequence = 1, duree = 1 } }
            };

            var createRes = await _prescriptionClient.CreateAsync(prescription);
            if (!createRes.IsSuccessStatusCode)
            {
                var error = await createRes.Content.ReadAsStringAsync();
                Assert.True(false, $"Setup Failed: Could not create initial prescription. Status: {createRes.StatusCode}. Error: {error}");
            }

            var created = JsonConvert.DeserializeObject<dynamic>(await createRes.Content.ReadAsStringAsync());
            int presId = created.id != null ? (int)created.id : (int)created.prescriptionId;

            // 2. Hijack to patient 2 (We need a second patient)
            var patient2 = new
            {
                Nom = "Pat2", Prenom = "Pat2", Email = "pat2@test.com", Telephone = "0222222222", Adresse = "Addr", Sexe = "F", DateNaissance = "1990-01-01"
            };
            var p2Res = await _prescriptionClient.PostAsync("/api/patients", patient2);
            var p2 = JsonConvert.DeserializeObject<dynamic>(await p2Res.Content.ReadAsStringAsync());
            int p2Id = (int)p2.patientId;

            var update = new
            {
                patientId = p2Id, // CHANGE
                dateExpiration = DateTime.UtcNow.AddDays(30),
                statut = "Active",
                details = new[] { new { medicationId = medId, quantite = 1, posologie = "X", frequence = 1, duree = 1 } }
            };

            var response = await _prescriptionClient.PutAsync($"/api/prescriptions/{presId}", update);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task CreatePrescription_PreventsExpiredMedication()
        {
            // CONFIRMATION: System now rejects prescribing medications that have expired.

            // 1. Get a patient
            var patRes = await _prescriptionClient.GetAsync("/api/patients");
            var pats = JsonConvert.DeserializeObject<dynamic>(await patRes.Content.ReadAsStringAsync());
            int patId = (int)pats[0].patientId;

            // 2. Create expired medication
            var expiredMed = new
            {
                Nom = "Expired Med IDENTIFY v2",
                NomGenerique = "Test",
                Fabricant = "Test",
                Description = "Test description",
                DateExpiration = DateTime.UtcNow.AddYears(-1),
                Forme = "Tab", Dosage = "100", UnitéDosage = "mg", Stock = 100, ClasseTherapeutique = "Test"
            };
            var medRes = await _medicationClient.CreateAsync(expiredMed);
            Assert.Equal(HttpStatusCode.Created, medRes.StatusCode);
            var med = JsonConvert.DeserializeObject<dynamic>(await medRes.Content.ReadAsStringAsync());
            int medId = (int)med.medicationId;

            // 3. Prescribe it
            var prescription = new
            {
                patientId = patId,
                dateExpiration = DateTime.UtcNow.AddDays(30),
                details = new[] { new { medicationId = medId, quantite = 1, posologie = "X", frequence = 1, duree = 1 } }
            };

            var response = await _prescriptionClient.CreateAsync(prescription);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        #endregion
    }
}
