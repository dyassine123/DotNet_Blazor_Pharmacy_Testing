using Newtonsoft.Json;
using System.Text;
using Xunit.Abstractions;

namespace ProjetExamen.Tests.Unit.Helpers
{
    public class TraceabilityHelper : IDisposable
    {
        private readonly List<TestRecord> _testRecords = new();
        private readonly string _traceabilityFilePath;
        private readonly ITestOutputHelper _output;

        public TraceabilityHelper(ITestOutputHelper output = null)
        {
            _output = output;

            var reportsDir = Path.Combine(Directory.GetCurrentDirectory(), "TestResults", "Reports");
            Directory.CreateDirectory(reportsDir);

            _traceabilityFilePath = Path.Combine(reportsDir,
                $"TraceabilityReport_{DateTime.Now:yyyyMMdd_HHmmss}.json");
        }

        public void RecordTest(
            string testId,
            string testName,
            string[] requirementIds,
            string testType = "Unit",
            string priority = "Medium",
            object testData = null)
        {
            var record = new TestRecord
            {
                TestId = testId,
                TestName = testName,
                RequirementIds = requirementIds,
                TestType = testType,
                Priority = priority,
                TestData = testData,
                StartTime = DateTime.Now,
                Status = "Running"
            };

            _testRecords.Add(record);

            _output?.WriteLine($"📝 Test enregistré: {testId} - {testName}");
            _output?.WriteLine($"   Exigences: {string.Join(", ", requirementIds)}");
        }

        public void UpdateTestResult(
            string testId,
            string status,
            string screenshotPath = null,
            object result = null,
            Exception exception = null)
        {
            var record = _testRecords.FirstOrDefault(r => r.TestId == testId);
            if (record != null)
            {
                record.Status = status;
                record.EndTime = DateTime.Now;
                record.Duration = record.EndTime - record.StartTime;
                record.ScreenshotPath = screenshotPath;
                record.Result = result;
                record.Exception = exception?.Message;
                record.StackTrace = exception?.StackTrace;

                _output?.WriteLine($"📊 Résultat test {testId}: {status} ({(record.Duration.HasValue ? record.Duration.Value.TotalMilliseconds : 0)}ms)");
            }
        }

        public void GenerateTraceabilityMatrix()
        {
            var matrix = new TraceabilityMatrix
            {
                GeneratedAt = DateTime.Now,
                TotalTests = _testRecords.Count,
                Tests = _testRecords,
                Requirements = ExtractRequirements(_testRecords)
            };

            // Sauvegarder en JSON
            File.WriteAllText(_traceabilityFilePath,
                JsonConvert.SerializeObject(matrix, Formatting.Indented));

            // Générer un rapport HTML
            GenerateHtmlReport(matrix);

            _output?.WriteLine($"📋 Matrice de traçabilité générée: {_traceabilityFilePath}");
        }

        private List<RequirementCoverage> ExtractRequirements(List<TestRecord> tests)
        {
            var requirements = new Dictionary<string, RequirementCoverage>();

            foreach (var test in tests)
            {
                foreach (var reqId in test.RequirementIds)
                {
                    if (!requirements.ContainsKey(reqId))
                    {
                        requirements[reqId] = new RequirementCoverage
                        {
                            RequirementId = reqId,
                            TestIds = new List<string>()
                        };
                    }

                    requirements[reqId].TestIds.Add(test.TestId);
                }
            }

            return requirements.Values.ToList();
        }

        private void GenerateHtmlReport(TraceabilityMatrix matrix)
        {
            var htmlPath = Path.ChangeExtension(_traceabilityFilePath, ".html");

            var html = new StringBuilder();
            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html lang='fr'>");
            html.AppendLine("<head>");
            html.AppendLine("    <meta charset='UTF-8'>");
            html.AppendLine("    <title>Matrice de Traçabilité - Tests Unitaires</title>");
            html.AppendLine("    <style>");
            html.AppendLine("        body { font-family: Arial, sans-serif; margin: 20px; }");
            html.AppendLine("        table { border-collapse: collapse; width: 100%; margin-top: 20px; }");
            html.AppendLine("        th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }");
            html.AppendLine("        th { background-color: #4CAF50; color: white; }");
            html.AppendLine("        .success { background-color: #d4edda; color: #155724; }");
            html.AppendLine("        .failure { background-color: #f8d7da; color: #721c24; }");
            html.AppendLine("        .running { background-color: #fff3cd; color: #856404; }");
            html.AppendLine("        .screenshot { color: #007bff; cursor: pointer; }");
            html.AppendLine("    </style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");
            html.AppendLine($"    <h1>Matrice de Traçabilité des Tests</h1>");
            html.AppendLine($"    <p>Généré le: {matrix.GeneratedAt:yyyy-MM-dd HH:mm:ss}</p>");
            html.AppendLine($"    <p>Total tests: {matrix.TotalTests}</p>");

            // Tableau des exigences
            html.AppendLine("    <h2>Couverture des Exigences</h2>");
            html.AppendLine("    <table>");
            html.AppendLine("        <tr><th>ID Exigence</th><th>Tests Associés</th><th>Couverture</th></tr>");

            foreach (var req in matrix.Requirements)
            {
                html.AppendLine("        <tr>");
                html.AppendLine($"            <td>{req.RequirementId}</td>");
                html.AppendLine($"            <td>{string.Join(", ", req.TestIds)}</td>");
                html.AppendLine($"            <td>{req.TestIds.Count} test(s)</td>");
                html.AppendLine("        </tr>");
            }

            html.AppendLine("    </table>");

            // Tableau détaillé des tests
            html.AppendLine("    <h2>Détail des Tests</h2>");
            html.AppendLine("    <table>");
            html.AppendLine("        <tr><th>ID Test</th><th>Nom</th><th>Exigences</th><th>Statut</th><th>Durée</th><th>Screenshot</th></tr>");

            foreach (var test in matrix.Tests)
            {
                var statusClass = test.Status.ToLower();
                html.AppendLine($"        <tr class='{statusClass}'>");
                html.AppendLine($"            <td>{test.TestId}</td>");
                html.AppendLine($"            <td>{test.TestName}</td>");
                html.AppendLine($"            <td>{string.Join(", ", test.RequirementIds)}</td>");
                html.AppendLine($"            <td>{test.Status}</td>");
                html.AppendLine($"            <td>{test.Duration?.TotalMilliseconds ?? 0} ms</td>");

                if (!string.IsNullOrEmpty(test.ScreenshotPath))
                {
                    var relativePath = Path.GetRelativePath(Directory.GetCurrentDirectory(), test.ScreenshotPath);
                    html.AppendLine($"            <td class='screenshot' onclick=\"window.open('{relativePath}', '_blank')\">📷 Voir</td>");
                }
                else
                {
                    html.AppendLine($"            <td>-</td>");
                }

                html.AppendLine("        </tr>");
            }

            html.AppendLine("    </table>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");

            File.WriteAllText(htmlPath, html.ToString());
        }

        public void Dispose()
        {
            GenerateTraceabilityMatrix();
        }
    }

    public class TestRecord
    {
        public string TestId { get; set; }
        public string TestName { get; set; }
        public string[] RequirementIds { get; set; }
        public string TestType { get; set; }
        public string Priority { get; set; }
        public object TestData { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public TimeSpan? Duration { get; set; }
        public string Status { get; set; }
        public string ScreenshotPath { get; set; }
        public object Result { get; set; }
        public string Exception { get; set; }
        public string StackTrace { get; set; }
    }

    public class RequirementCoverage
    {
        public string RequirementId { get; set; }
        public List<string> TestIds { get; set; }
    }

    public class TraceabilityMatrix
    {
        public DateTime GeneratedAt { get; set; }
        public int TotalTests { get; set; }
        public List<TestRecord> Tests { get; set; }
        public List<RequirementCoverage> Requirements { get; set; }
    }
}