using Newtonsoft.Json;
using System.Text;
using Xunit.Abstractions;

namespace ProjetExamen.Tests.Unit.Helpers
{
    public class TestLogger : IDisposable
    {
        private readonly StringBuilder _logBuilder = new();
        private readonly string _logFilePath;
        private readonly ITestOutputHelper _output;

        public TestLogger(string testName, ITestOutputHelper output = null)
        {
            _output = output;

            var logsDir = Path.Combine(Directory.GetCurrentDirectory(), "TestResults", "Logs");
            Directory.CreateDirectory(logsDir);

            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            _logFilePath = Path.Combine(logsDir, $"{testName}_{timestamp}.log");

            Log($"🚀 Début du test: {testName}");
            Log($"📅 Heure de début: {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");
        }

        public void Log(string message, string level = "INFO")
        {
            var timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
            var logEntry = $"[{timestamp}] [{level}] {message}";

            _logBuilder.AppendLine(logEntry);
            _output?.WriteLine(logEntry);
        }

        public void LogTestData(string label, object data)
        {
            Log($"📊 {label}: {JsonConvert.SerializeObject(data, Formatting.Indented)}");
        }

        public void LogException(Exception ex, string context = null)
        {
            Log($"❌ EXCEPTION {context}: {ex.GetType().Name} - {ex.Message}", "ERROR");
            Log($"📋 StackTrace: {ex.StackTrace}", "ERROR");

            if (ex.InnerException != null)
            {
                Log($"🔍 Inner Exception: {ex.InnerException.Message}", "ERROR");
            }
        }

        public void LogSuccess(string message)
        {
            Log($"✅ SUCCÈS: {message}", "SUCCESS");
        }

        public void LogFailure(string message)
        {
            Log($"❌ ÉCHEC: {message}", "FAILURE");
        }

        public void LogRequirement(string requirementId, string description)
        {
            Log($"📋 Exigence {requirementId}: {description}", "REQUIREMENT");
        }

        public void Dispose()
        {
            Log($"🏁 Fin du test à: {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");
            Log($"⏱️  Durée totale: {DateTime.Now - DateTime.Parse(_logBuilder.ToString().Split('[')[1].Split(']')[0]):hh\\:mm\\:ss\\.fff}");

            File.WriteAllText(_logFilePath, _logBuilder.ToString());

            _output?.WriteLine($"📄 Log sauvegardé: {_logFilePath}");
        }
    }
}