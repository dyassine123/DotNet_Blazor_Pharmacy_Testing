using Microsoft.Playwright;
using ProjetExamen.Tests.System.Pages;
using Xunit;
using System;
using System.IO;
using System.Threading;
using System.Diagnostics;

namespace ProjetExamen.Tests.System.Tests
{
    [Collection("SystemTests")]
    public class AuthenticationTests
    {
        private readonly PlaywrightFixture _fixture;

        public AuthenticationTests(PlaywrightFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task Login_WithInvalidCredentials_ShowsError()
        {
            // Arrange
            await using var context = await _fixture.Browser.NewContextAsync();
            var page = await context.NewPageAsync();
            
            var browserLogPath = Path.Combine(@"C:\Users\amine\OneDrive\Desktop\ProjetExamen", "TestResults", "Logs", "browser.log");
            var requestLogPath = Path.Combine(@"C:\Users\amine\OneDrive\Desktop\ProjetExamen", "TestResults", "Logs", "browser_requests.log");
            
            page.Console += (sender, e) => {
                File.AppendAllText(browserLogPath, $"[{DateTime.Now:HH:mm:ss}] {e.Type}: {e.Text}\n");
            };

            page.Request += (sender, e) => {
                 File.AppendAllText(requestLogPath, $"[{DateTime.Now:HH:mm:ss}] REQ: {e.Method} {e.Url}\n");
            };

            page.Response += (sender, e) => {
                 File.AppendAllText(requestLogPath, $"[{DateTime.Now:HH:mm:ss}] RES: {e.Status} {e.Url}\n");
            };

            var loginPage = new LoginPage(page);
            bool isError = false;

            try
            {
                // Act
                await loginPage.GotoAsync();
                await loginPage.LoginAsync("user@example.com", "WrongPassword!", waitForDashboard: false);
                
                // Wait for error message to appear in UI
                await page.WaitForSelectorAsync(".alert-danger", new PageWaitForSelectorOptions { Timeout = 5000 });
                
                isError = await loginPage.IsInvalidPasswordErrorVisible();
            }
            finally
            {
                // Capture screenshot for traceability
                var projectRoot = @"C:\Users\amine\OneDrive\Desktop\ProjetExamen";
                var screenshotDir = global::System.IO.Path.Combine(projectRoot, "TestResults", "Traceability");
                global::System.IO.Directory.CreateDirectory(screenshotDir);
                
                var timestamp = global::System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var screenshotPath = global::System.IO.Path.Combine(screenshotDir, $"Login_Invalid_Attempt_{timestamp}.png");
                await page.ScreenshotAsync(new PageScreenshotOptions { Path = screenshotPath });
                
                Assert.True(isError);
            }
        }
    }

    [CollectionDefinition("SystemTests")]
    public class SystemTestCollection : ICollectionFixture<PlaywrightFixture> { }

    public class PlaywrightFixture : IAsyncLifetime
    {
        public IPlaywright Playwright { get; private set; } = null!;
        public IBrowser Browser { get; private set; } = null!;
        private global::System.Diagnostics.Process? _backendProcess;
        private global::System.Diagnostics.Process? _frontendProcess;

        public async Task InitializeAsync()
        {
            Playwright = await Microsoft.Playwright.Playwright.CreateAsync();
            Browser = await Playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
            await StartApplicationsAsync();
        }

        private async Task StartApplicationsAsync()
        {
            var projectRoot = @"C:\Users\amine\OneDrive\Desktop\ProjetExamen";
            var logDir = global::System.IO.Path.Combine(projectRoot, "TestResults", "Logs");
            global::System.IO.Directory.CreateDirectory(logDir);

            var frontendWasmConfig = Path.Combine(projectRoot, "FrontEnd", "wwwroot", "appsettings.json");
            var backupConfig = Path.Combine(projectRoot, "FrontEnd", "wwwroot", "appsettings.json.bak");
            
            // Backup existing if any
            if (File.Exists(frontendWasmConfig))
            {
                File.Copy(frontendWasmConfig, backupConfig, true);
            }

            var configJson = "{\"BackendUrl\": \"http://localhost:5150/\"}";
            File.WriteAllText(frontendWasmConfig, configJson);

            // Start Backend
            _backendProcess = StartDotNetRun(
                Path.Combine(projectRoot, "ProjetExamen"), 
                "http://localhost:5150", 
                Path.Combine(logDir, "backend.log"));
            
            // Start Frontend
            _frontendProcess = StartDotNetRun(
                Path.Combine(projectRoot, "FrontEnd"), 
                "http://localhost:5250", 
                Path.Combine(logDir, "frontend.log"));

            // Poll in parallel for faster startup
            var backendTask = WaitForUrlAsync("http://localhost:5150/api/Auth/login", 45000);
            var frontendTask = WaitForUrlAsync("http://localhost:5250/", 45000);

            await global::System.Threading.Tasks.Task.WhenAll(backendTask, frontendTask);

            bool backendReady = await backendTask;
            bool frontendReady = await frontendTask;

            if (!backendReady || !frontendReady)
            {
                var errorMsg = $"Applications failed to start after 45s. Backend ready: {backendReady}, Frontend ready: {frontendReady}. Check logs in {logDir}";
                File.AppendAllText(Path.Combine(logDir, "fixture_error.log"), errorMsg + "\n");
                throw new Exception(errorMsg);
            }

            // EXTRA VERIFICATION: Can we actually see the appsettings.json from the network?
            try {
                using var client = new global::System.Net.Http.HttpClient();
                var configContent = await client.GetStringAsync("http://localhost:5250/appsettings.json");
                File.AppendAllText(Path.Combine(logDir, "fixture_error.log"), $"VERIFIED appsettings.json content: {configContent}\n");
            } catch (Exception ex) {
                File.AppendAllText(Path.Combine(logDir, "fixture_error.log"), $"WARNING: Could not verify appsettings.json via network: {ex.Message}\n");
            }

            File.AppendAllText(Path.Combine(logDir, "fixture_error.log"), "Applications started successfully.\n");
        }

        private async Task<bool> WaitForUrlAsync(string url, int timeoutMs)
        {
            using var client = new global::System.Net.Http.HttpClient();
            var stopwatch = global::System.Diagnostics.Stopwatch.StartNew();
            while (stopwatch.ElapsedMilliseconds < timeoutMs)
            {
                try
                {
                    using var cts = new global::System.Threading.CancellationTokenSource(5000);
                    var response = await client.GetAsync(url, cts.Token);
                    // Any response from the server (even error codes) means it's listening, except for specific transient network errors
                    if (response.IsSuccessStatusCode || 
                        response.StatusCode == global::System.Net.HttpStatusCode.Unauthorized || 
                        response.StatusCode == global::System.Net.HttpStatusCode.NotFound ||
                        response.StatusCode == global::System.Net.HttpStatusCode.MethodNotAllowed ||
                        response.StatusCode == global::System.Net.HttpStatusCode.BadRequest)
                        return true;
                }
                catch { /* Ignore and retry */ }
                
                if ((_backendProcess?.HasExited ?? false) || (_frontendProcess?.HasExited ?? false))
                {
                    return false;
                }

                await global::System.Threading.Tasks.Task.Delay(2000);
            }
            return false;
        }

        private global::System.Diagnostics.Process StartDotNetRun(string projectPath, string url, string logPath, string? additionalArgs = null)
        {
            var arguments = $"run --project \"{projectPath}\" --urls {url}";
            if (!string.IsNullOrEmpty(additionalArgs))
            {
                arguments += $" -- {additionalArgs}";
            }

            var startInfo = new global::System.Diagnostics.ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = projectPath
            };

            if (!string.IsNullOrEmpty(additionalArgs) && additionalArgs.Contains("="))
            {
                var parts = additionalArgs.Split('=');
                if (parts.Length == 2)
                {
                    // Set as environment variable for the process
                    startInfo.EnvironmentVariables[parts[0]] = parts[1];
                }
            }

            var process = new global::System.Diagnostics.Process { StartInfo = startInfo };

            process.OutputDataReceived += (s, e) => { if (e.Data != null) global::System.IO.File.AppendAllText(logPath, e.Data + "\n"); };
            process.ErrorDataReceived += (s, e) => { if (e.Data != null) global::System.IO.File.AppendAllText(logPath, "ERROR: " + e.Data + "\n"); };

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            return process;
        }

        public async Task DisposeAsync()
        {
            try
            {
                if (_backendProcess != null && !_backendProcess.HasExited)
                {
                    _backendProcess.Kill(true);
                    _backendProcess.Dispose();
                }
                if (_frontendProcess != null && !_frontendProcess.HasExited)
                {
                    _frontendProcess.Kill(true);
                    _frontendProcess.Dispose();
                }

                // Restore or delete temporary config
                var projectRoot = @"C:\Users\amine\OneDrive\Desktop\ProjetExamen";
                var frontendWasmConfig = global::System.IO.Path.Combine(projectRoot, "FrontEnd", "wwwroot", "appsettings.json");
                var backupConfig = global::System.IO.Path.Combine(projectRoot, "FrontEnd", "wwwroot", "appsettings.json.bak");

                if (global::System.IO.File.Exists(backupConfig))
                {
                    global::System.IO.File.Copy(backupConfig, frontendWasmConfig, true);
                    global::System.IO.File.Delete(backupConfig);
                }
                else if (global::System.IO.File.Exists(frontendWasmConfig))
                {
                    global::System.IO.File.Delete(frontendWasmConfig);
                }
            }
            catch { }
            
            if (Browser != null)
                await Browser.DisposeAsync();
            
            Playwright?.Dispose();
        }

        public void Dispose()
        {
            // Empty to satisfy IDisposable if needed, or just let IAsyncLifetime handle it
        }
    }
}
