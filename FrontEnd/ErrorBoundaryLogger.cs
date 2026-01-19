using Microsoft.AspNetCore.Components.Web;

namespace FrontEnd
{
    public class ErrorBoundaryLogger : IErrorBoundaryLogger
    {
        public Task LogErrorAsync(Exception exception)
        {
            Console.Error.WriteLine("🔥 BLAZOR ERROR:");
            Console.Error.WriteLine(exception.ToString());
            return Task.CompletedTask;
        }

        ValueTask IErrorBoundaryLogger.LogErrorAsync(Exception exception)
        {
            throw new NotImplementedException();
        }
    }
}
