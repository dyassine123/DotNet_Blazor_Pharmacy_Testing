using System.Drawing;
using System.Drawing.Imaging;
using System.Text;
using Newtonsoft.Json;
using Xunit;

namespace ProjetExamen.Tests.Unit.Helpers
{
    public class ScreenshotHelper
    {
        private static readonly string ScreenshotsDir = Path.Combine(
            Directory.GetCurrentDirectory(), "TestResults", "Screenshots");

        public ScreenshotHelper()
        {
            Directory.CreateDirectory(ScreenshotsDir);
        }

        public string CaptureTestState(string testName, object? testData = null, string? status = null)
        {
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
            var filename = $"{testName}_{timestamp}_{status ?? "INFO"}.png";
            var filepath = Path.Combine(ScreenshotsDir, filename);

            try
            {
                // Créer une image avec les informations du test
                using var bitmap = new Bitmap(800, 600);
                using var graphics = Graphics.FromImage(bitmap);

                // Fond blanc
                graphics.Clear(Color.White);

                // Ajouter les informations du test
                var font = new Font("Arial", 12);
                var brush = new SolidBrush(Color.Black);

                var info = new StringBuilder();
                info.AppendLine($"Test: {testName}");
                info.AppendLine($"Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                info.AppendLine($"Status: {status ?? "N/A"}");

                if (testData != null)
                {
                    info.AppendLine("Données de test:");
                    info.AppendLine(JsonConvert.SerializeObject(testData, Formatting.Indented));
                }

                graphics.DrawString(info.ToString(), font, brush, new PointF(10, 10));

                // Sauvegarder l'image
                bitmap.Save(filepath, ImageFormat.Png);

                // Créer un fichier JSON avec les métadonnées
                var metadata = new
                {
                    TestName = testName,
                    Timestamp = DateTime.Now,
                    Status = status,
                    ScreenshotPath = filepath,
                    TestData = testData
                };

                var metadataPath = Path.ChangeExtension(filepath, ".json");
                File.WriteAllText(metadataPath, JsonConvert.SerializeObject(metadata, Formatting.Indented));

                return filepath;
            }
            catch (Exception ex)
            {
                // Fallback: créer un fichier texte si l'image échoue
                var textPath = Path.ChangeExtension(filepath, ".txt");
                File.WriteAllText(textPath, $"Test: {testName}\nError: {ex.Message}\nData: {testData}");
                return textPath;
            }
        }

        public string CaptureFailure(string testName, Exception exception, object? testData = null)
        {
            var filepath = CaptureTestState(testName, testData, "FAILURE");

            // Ajouter les détails de l'exception
            var exceptionPath = Path.ChangeExtension(filepath, ".exception.json");
            var exceptionInfo = new
            {
                ExceptionType = exception.GetType().Name,
                ExceptionMessage = exception.Message,
                StackTrace = exception.StackTrace,
                InnerException = exception.InnerException?.Message
            };

            File.WriteAllText(exceptionPath, JsonConvert.SerializeObject(exceptionInfo, Formatting.Indented));

            return filepath;
        }

        public string CaptureSuccess(string testName, object? result = null, object? testData = null)
        {
            var filepath = CaptureTestState(testName, testData, "SUCCESS");

            if (result != null)
            {
                var resultPath = Path.ChangeExtension(filepath, ".result.json");
                File.WriteAllText(resultPath, JsonConvert.SerializeObject(result, Formatting.Indented));
            }

            return filepath;
        }
    }
}