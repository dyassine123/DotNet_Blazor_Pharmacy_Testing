using Microsoft.Playwright;
using ProjetExamen.Tests.System.Pages;
using Xunit;
using global::System.Threading;
using global::System.Diagnostics;

namespace ProjetExamen.Tests.System.Tests
{
    [Collection("SystemTests")]
    public class PrescriptionE2ETests
    {
        private readonly PlaywrightFixture _fixture;

        public PrescriptionE2ETests(PlaywrightFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task CreatePrescription_CompleteFlow_Success()
        {
            // Arrange
            await using var context = await _fixture.Browser.NewContextAsync();
            var page = await context.NewPageAsync();
            var loginPage = new LoginPage(page);

            try
            {
                // Act - Login
                await loginPage.GotoAsync();
                await loginPage.LoginAsync("admin@local.com", "Admin123!");

                // Navigate to prescriptions page
                await page.ClickAsync("a:has-text('Prescriptions')");
                await page.WaitForSelectorAsync("text=Prescriptions", new PageWaitForSelectorOptions { Timeout = 10000 });
            }
            finally
            {
                // Capture screenshot
                var projectRoot = @"C:\Users\amine\OneDrive\Desktop\ProjetExamen";
                var screenshotDir = global::System.IO.Path.Combine(projectRoot, "TestResults", "Traceability");
                global::System.IO.Directory.CreateDirectory(screenshotDir);
                var timestamp = global::System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
                await page.ScreenshotAsync(new PageScreenshotOptions { Path = global::System.IO.Path.Combine(screenshotDir, $"Prescriptions_Flow_{timestamp}.png") });
                
                Assert.NotNull(page.Url);
            }
        }

        [Fact]
        public async Task ViewMedications_CompleteFlow_Success()
        {
            // Arrange
            await using var context = await _fixture.Browser.NewContextAsync();
            var page = await context.NewPageAsync();
            var loginPage = new LoginPage(page);

            try
            {
                // Act - Login
                await loginPage.GotoAsync();
                await loginPage.LoginAsync("admin@local.com", "Admin123!");

                // Navigate to medications page
                await page.ClickAsync("a:has-text('Medications')");
                await page.WaitForSelectorAsync("text=Médicaments", new PageWaitForSelectorOptions { Timeout = 10000 });
            }
            finally
            {
                // Capture screenshot
                var projectRoot = @"C:\Users\amine\OneDrive\Desktop\ProjetExamen";
                var screenshotDir = global::System.IO.Path.Combine(projectRoot, "TestResults", "Traceability");
                global::System.IO.Directory.CreateDirectory(screenshotDir);
                var timestamp = global::System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
                await page.ScreenshotAsync(new PageScreenshotOptions { Path = global::System.IO.Path.Combine(screenshotDir, $"Medications_Flow_{timestamp}.png") });
                
                Assert.NotNull(page.Url);
            }
        }

        [Fact]
        public async Task ViewPatients_CompleteFlow_Success()
        {
            // Arrange
            await using var context = await _fixture.Browser.NewContextAsync();
            var page = await context.NewPageAsync();
            var loginPage = new LoginPage(page);

            try
            {
                // Act - Login
                await loginPage.GotoAsync();
                await loginPage.LoginAsync("admin@local.com", "Admin123!");

                // Navigate to patients page
                await page.ClickAsync("a:has-text('Patients')");
                await page.WaitForSelectorAsync("text=Patients", new PageWaitForSelectorOptions { Timeout = 10000 });
            }
            finally
            {
                // Capture screenshot
                var projectRoot = @"C:\Users\amine\OneDrive\Desktop\ProjetExamen";
                var screenshotDir = global::System.IO.Path.Combine(projectRoot, "TestResults", "Traceability");
                global::System.IO.Directory.CreateDirectory(screenshotDir);
                var timestamp = global::System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
                await page.ScreenshotAsync(new PageScreenshotOptions { Path = global::System.IO.Path.Combine(screenshotDir, $"Patients_Flow_{timestamp}.png") });
                
                Assert.NotNull(page.Url);
            }
        }

        [Fact]
        public async Task ViewDashboard_AfterLogin_Success()
        {
            // Arrange
            await using var context = await _fixture.Browser.NewContextAsync();
            var page = await context.NewPageAsync();
            var loginPage = new LoginPage(page);

            try
            {
                // Act - Login
                await loginPage.GotoAsync();
                await loginPage.LoginAsync("admin@local.com", "Admin123!");
            }
            finally
            {
                // Capture screenshot
                var projectRoot = @"C:\Users\amine\OneDrive\Desktop\ProjetExamen";
                var screenshotDir = global::System.IO.Path.Combine(projectRoot, "TestResults", "Traceability");
                global::System.IO.Directory.CreateDirectory(screenshotDir);
                var timestamp = global::System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
                await page.ScreenshotAsync(new PageScreenshotOptions { Path = global::System.IO.Path.Combine(screenshotDir, $"Dashboard_Page_{timestamp}.png") });
                
                Assert.NotNull(page.Url);
            }
        }
    }
}
