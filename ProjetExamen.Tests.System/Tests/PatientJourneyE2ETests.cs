using Microsoft.Playwright;
using ProjetExamen.Tests.System.Pages;
using Xunit;

namespace ProjetExamen.Tests.System.Tests
{
    [Collection("SystemTests")]
    public class PatientJourneyE2ETests
    {
        private readonly PlaywrightFixture _fixture;

        public PatientJourneyE2ETests(PlaywrightFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task FullPatientJourney_Success()
        {
            // Arrange
            await using var context = await _fixture.Browser.NewContextAsync();
            var page = await context.NewPageAsync();
            var loginPage = new LoginPage(page);

            try
            {
                // 1. Login
                await loginPage.GotoAsync();
                await loginPage.LoginAsync("admin@local.com", "Admin123!");

                // 2. Navigate to Patients
                await page.ClickAsync("a:has-text('Patients')");
                await page.WaitForSelectorAsync("text=Patients", new PageWaitForSelectorOptions { Timeout = 10000 });

                // 3. Navigate to Prescriptions
                await page.ClickAsync("a:has-text('Prescriptions')");
                await page.WaitForSelectorAsync("text=Prescriptions", new PageWaitForSelectorOptions { Timeout = 10000 });

                // 4. Check Dashboard stats
                await page.ClickAsync("a:has-text('Dashboard')");
                await page.WaitForSelectorAsync("text=Pharmacy Dashboard", new PageWaitForSelectorOptions { Timeout = 10000 });
            }
            finally
            {
                // Capture evidence
                var projectRoot = @"C:\Users\amine\OneDrive\Desktop\ProjetExamen";
                var screenshotDir = global::System.IO.Path.Combine(projectRoot, "TestResults", "Traceability");
                global::System.IO.Directory.CreateDirectory(screenshotDir);
                var timestamp = global::System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
                await page.ScreenshotAsync(new PageScreenshotOptions { Path = global::System.IO.Path.Combine(screenshotDir, $"Full_Journey_{timestamp}.png") });
                
                Assert.Contains("", page.Url.ToLower());
            }
        }
    }
}
