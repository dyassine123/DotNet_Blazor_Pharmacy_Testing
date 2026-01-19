using Microsoft.Playwright;

namespace ProjetExamen.Tests.System.Pages
{
    public class LoginPage
    {
        private readonly IPage _page;

        public LoginPage(IPage page)
        {
            _page = page;
        }

        public async Task GotoAsync()
        {
            await _page.GotoAsync("http://localhost:5250/login");
        }

        public async Task LoginAsync(string email, string password, bool waitForDashboard = true)
        {
            // Blazor InputText without type defaults to text, targeting by class or order
            await _page.FillAsync("input.glass-input:not([type='password'])", email);
            await _page.FillAsync("input[type='password']", password);
            
            // Click and wait for a dashboard element to appear
            await _page.ClickAsync("button[type='submit']");
            
            if (waitForDashboard)
            {
                // Wait for heading or specific dashboard element instead of strict URL wait
                await _page.WaitForSelectorAsync("h3, .dashboard-container", new PageWaitForSelectorOptions { Timeout = 10000 });
            }
        }

        public async Task<bool> IsInvalidPasswordErrorVisible()
        {
            // Blazor error message is in a div with class alert-danger
            return await _page.IsVisibleAsync(".alert-danger");
        }
    }
}
