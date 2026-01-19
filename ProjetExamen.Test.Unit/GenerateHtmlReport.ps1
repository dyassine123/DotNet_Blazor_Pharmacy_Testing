# GenerateHtmlReport.ps1
param(
    [string]$ResultsFile,
    [string]$OutputFile
)

# Lire le fichier TRX
$results = [xml](Get-Content $ResultsFile)

# Générer le HTML
$html = @"
<!DOCTYPE html>
<html lang='fr'>
<head>
    <meta charset='UTF-8'>
    <title>Rapport de Tests Unitaires</title>
    <style>
        body { font-family: 'Segoe UI', Arial, sans-serif; margin: 40px; background: #f5f5f5; }
        .container { max-width: 1200px; margin: 0 auto; background: white; padding: 30px; border-radius: 10px; box-shadow: 0 0 20px rgba(0,0,0,0.1); }
        h1 { color: #2c3e50; border-bottom: 3px solid #3498db; padding-bottom: 10px; }
        .summary { display: flex; gap: 20px; margin: 30px 0; }
        .summary-card { flex: 1; padding: 20px; border-radius: 8px; text-align: center; color: white; }
        .total { background: #3498db; }
        .passed { background: #2ecc71; }
        .failed { background: #e74c3c; }
        .skipped { background: #f39c12; }
        .card-number { font-size: 36px; font-weight: bold; }
        .card-label { font-size: 14px; margin-top: 10px; }
        table { width: 100%; border-collapse: collapse; margin-top: 20px; }
        th, td { padding: 12px; text-align: left; border-bottom: 1px solid #ddd; }
        th { background-color: #34495e; color: white; }
        tr:hover { background-color: #f5f5f5; }
        .test-passed { color: #27ae60; }
        .test-failed { color: #c0392b; }
        .test-skipped { color: #f39c12; }
        .timestamp { color: #7f8c8d; font-size: 14px; margin-top: 30px; }
        .screenshot-link { color: #2980b9; text-decoration: none; }
        .screenshot-link:hover { text-decoration: underline; }
        .requirements { background: #ecf0f1; padding: 15px; border-radius: 5px; margin: 20px 0; }
        .requirement { margin: 5px 0; padding: 5px 10px; background: #bdc3c7; border-radius: 3px; display: inline-block; margin-right: 10px; }
    </style>
</head>
<body>
    <div class='container'>
        <h1>📊 Rapport de Tests Unitaires - ProjetExamen</h1>
        <div class='timestamp'>Généré le: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')</div>
        
        <div class='summary'>
            <div class='summary-card total'>
                <div class='card-number'>$($results.TestRun.ResultSummary.Counters.total)</div>
                <div class='card-label'>Tests Totaux</div>
            </div>
            <div class='summary-card passed'>
                <div class='card-number'>$($results.TestRun.ResultSummary.Counters.passed)</div>
                <div class='card-label'>Tests Passés</div>
            </div>
            <div class='summary-card failed'>
                <div class='card-number'>$($results.TestRun.ResultSummary.Counters.failed)</div>
                <div class='card-label'>Tests Échoués</div>
            </div>
            <div class='summary-card skipped'>
                <div class='card-number'>$($results.TestRun.ResultSummary.Counters.skipped)</div>
                <div class='card-label'>Tests Ignorés</div>
            </div>
        </div>
        
        <h2>📋 Détail des Tests</h2>
        <table>
            <tr>
                <th>Nom du Test</th>
                <th>Catégorie</th>
                <th>Durée</th>
                <th>Résultat</th>
                <th>Screenshot</th>
            </tr>
"@

# Ajouter chaque test
foreach ($testResult in $results.TestRun.Results.UnitTestResult) {
    $testName = $testResult.testName
    $duration = $testResult.duration
    $outcome = $testResult.outcome
    $className = $testName.Split('.')[-2]
    
    $outcomeClass = "test-$($outcome.ToLower())"
    $outcomeIcon = switch ($outcome) {
        "Passed" { "✅" }
        "Failed" { "❌" }
        "Skipped" { "⏭️" }
        default { "❓" }
    }
    
    # Chercher les screenshots
    $screenshotPath = ""
    $screenshotsDir = "TestResults/Screenshots"
    if (Test-Path $screenshotsDir) {
        $matchingScreenshots = Get-ChildItem $screenshotsDir -Filter "*$($testName.Replace('.', '_'))*.png" -Recurse
        if ($matchingScreenshots.Count -gt 0) {
            $relativePath = $matchingScreenshots[0].FullName.Replace([System.IO.Path]::GetFullPath("."), ".")
            $screenshotPath = "<a href='$relativePath' class='screenshot-link' target='_blank'>📸 Voir</a>"
        }
    }
    
    $html += @"
            <tr>
                <td>$testName</td>
                <td>$className</td>
                <td>$duration</td>
                <td class='$outcomeClass'>$outcomeIcon $outcome</td>
                <td>$screenshotPath</td>
            </tr>
"@
}

$html += @"
        </table>
        
        <h2>🎯 Exigences Couvertes</h2>
        <div class='requirements'>
            <div class='requirement'>RM-AUTH-01: Email valide</div>
            <div class='requirement'>RM-AUTH-02: Mot de passe ≥ 8</div>
            <div class='requirement'>RM-PRES-01: ≥1 médicament</div>
            <div class='requirement'>RM-PRES-02: Quantité > 0</div>
            <div class='requirement'>RM-STOCK-02: Stock suffisant</div>
            <div class='requirement'>RM-STOCK-03: Transaction stock</div>
            <div class='requirement'>RM-AUD-01: Audit actions</div>
        </div>
        
        <div class='timestamp'>
            <p>🔧 Outils utilisés: xUnit, Moq, ScreenshotHelper, TraceabilityHelper</p>
            <p>📁 Résultats complets dans: TestResults/</p>
        </div>
    </div>
</body>
</html>
"@

# Sauvegarder le fichier HTML
$html | Out-File -FilePath $OutputFile -Encoding UTF8
Write-Host "✅ Rapport HTML généré: $OutputFile"