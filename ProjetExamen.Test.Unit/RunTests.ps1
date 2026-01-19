# RunTests.ps1 - Version améliorée avec capture d'erreurs, screenshots et rapports
param(
    [string]$Category = "Unit",
    [switch]$GenerateReport,
    [switch]$OpenResults
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  LANCEMENT DES TESTS UNITAIRES" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Date: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')" -ForegroundColor Yellow
Write-Host "Categorie: $Category" -ForegroundColor Yellow
Write-Host ""

# Créer les répertoires
$resultsDir = "..\TestResults"
$reportsDir = "$resultsDir\Reports"
$screenshotsDir = "$resultsDir\Screenshots"
$logsDir = "$resultsDir\Logs"
$errorsDir = "$resultsDir\Errors"

# Nettoyer et créer les dossiers
Write-Host "Preparation des dossiers..." -ForegroundColor Gray
if (Test-Path $resultsDir) {
    Remove-Item $resultsDir -Recurse -Force -ErrorAction SilentlyContinue
}

New-Item -ItemType Directory -Force -Path $resultsDir | Out-Null
New-Item -ItemType Directory -Force -Path $reportsDir | Out-Null
New-Item -ItemType Directory -Force -Path $screenshotsDir | Out-Null
New-Item -ItemType Directory -Force -Path $logsDir | Out-Null
New-Item -ItemType Directory -Force -Path $errorsDir | Out-Null

Write-Host "Dossiers crees: $resultsDir" -ForegroundColor Green

# Variables
$timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
$logFile = "$logsDir\TestRun_$timestamp.log"
$resultsFile = "$reportsDir\TestResults_$timestamp.trx"
$htmlReport = "$reportsDir\TestReport_$timestamp.html"
$jsonReport = "$reportsDir\TestDetails_$timestamp.json"

# Logging function
function Write-Log {
    param(
        [string]$Message,
        [string]$Level = "INFO",
        [string]$Color = "White"
    )
    
    $timestamp = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
    $logMessage = "[$timestamp] [$Level] $Message"
    
    Write-Host $Message -ForegroundColor $Color
    Add-Content -Path $logFile -Value $logMessage
}

# Capture d'erreur function
function Capture-Error {
    param(
        [string]$TestName,
        [string]$ErrorMessage,
        [string]$StackTrace,
        [object]$TestData = $null
    )
    
    $errorId = [Guid]::NewGuid().ToString().Substring(0, 8)
    $errorDir = "$errorsDir\$TestName"
    New-Item -ItemType Directory -Force -Path $errorDir | Out-Null
    
    # Create error report
    $errorReport = @{
        ErrorId = $errorId
        Timestamp = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
        TestName = $TestName
        ErrorMessage = $ErrorMessage
        StackTrace = $StackTrace
        TestData = $TestData
        Environment = @{
            MachineName = $env:COMPUTERNAME
            UserName = $env:USERNAME
            OS = [System.Environment]::OSVersion.VersionString
            PowerShellVersion = $PSVersionTable.PSVersion.ToString()
        }
    }
    
    $errorFile = "$errorDir\Error_$errorId.json"
    $errorReport | ConvertTo-Json -Depth 5 | Out-File -FilePath $errorFile -Encoding UTF8
    
    # Capture state as "screenshot"
    $screenshotData = @{
        ErrorId = $errorId
        TestName = $TestName
        Status = "ERROR"
        Timestamp = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
        Error = @{
            Type = "Exception"
            Message = $ErrorMessage
            StackTrace = $StackTrace
        }
        TestData = $TestData
    }
    
    $screenshotFile = "$screenshotsDir\Error_${errorId}.json"
    $screenshotData | ConvertTo-Json -Depth 5 | Out-File -FilePath $screenshotFile -Encoding UTF8
    
    return @{
        ErrorId = $errorId
        ErrorFile = $errorFile
        ScreenshotFile = $screenshotFile
    }
}

Write-Log "Démarrage de l'exécution des tests..." -Level "INFO" -Color "Cyan"
Write-Log "Fichier de log: $logFile" -Level "INFO" -Color "Gray"
Write-Log "Fichier de résultats: $resultsFile" -Level "INFO" -Color "Gray"
Write-Log ""

# Construire la commande de test
$testCommand = "dotnet test"
$testOutputFile = "$logsDir\TestOutput_$timestamp.txt"

if ($Category -ne "All") {
    $testCommand += " --filter `"Category=$Category`""
    Write-Log "Filtre appliqué: Category=$Category" -Level "INFO" -Color "Yellow"
}

$testCommand += " --logger `"trx;LogFileName=$resultsFile`""
$testCommand += " --verbosity detailed"
$testCommand += " --blame-hang"
$testCommand += " --blame-hang-timeout 30s"
$testCommand += " --diag `"$logsDir\diagnostic.log`""

Write-Log "Commande exécutée:" -Level "INFO" -Color "Cyan"
Write-Log "$testCommand" -Level "DEBUG" -Color "Gray"
Write-Log ""

# Capture de l'état avant les tests
$preTestState = @{
    Timestamp = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
    TestCategory = $Category
    Command = $testCommand
    Directories = @{
        Results = $resultsDir
        Reports = $reportsDir
        Screenshots = $screenshotsDir
        Logs = $logsDir
        Errors = $errorsDir
    }
}

$preTestState | ConvertTo-Json | Out-File -FilePath "$logsDir\PreTestState_$timestamp.json"

# Exécuter les tests
Write-Log "Execution des tests en cours..." -Level "INFO" -Color "Yellow"
$startTime = Get-Date

$testResults = @{
    Success = $false
    ExitCode = 0
    Errors = @()
    Duration = $null
}

try {
    # Exécuter les tests et capturer la sortie
    Write-Log "Démarrage des tests dotnet..." -Level "INFO" -Color "Gray"
    
    # Capturer la sortie détaillée
    $processInfo = New-Object System.Diagnostics.ProcessStartInfo
    $processInfo.FileName = "dotnet"
    $processInfo.Arguments = $testCommand.Substring(8)  # Enlever "dotnet test"
    $processInfo.RedirectStandardOutput = $true
    $processInfo.RedirectStandardError = $true
    $processInfo.UseShellExecute = $false
    $processInfo.CreateNoWindow = $true
    
    $process = New-Object System.Diagnostics.Process
    $process.StartInfo = $processInfo
    $process.Start() | Out-Null
    
    $stdOutput = $process.StandardOutput.ReadToEnd()
    $stdError = $process.StandardError.ReadToEnd()
    $process.WaitForExit()
    
    $testResults.ExitCode = $process.ExitCode
    
    # Sauvegarder la sortie
    $stdOutput | Out-File -FilePath $testOutputFile -Encoding UTF8
    if ($stdError) {
        "$stdError" | Out-File -FilePath "$logsDir\TestErrors_$timestamp.txt" -Encoding UTF8
    }
    
    # Analyser la sortie pour détecter les échecs
    if ($stdOutput -match "Échec|Failure|Failed tests:|Test Run Failed") {
        Write-Log "Des tests ont échoué détectés dans la sortie" -Level "WARNING" -Color "Red"
        
        # Extraire les erreurs
        $errorLines = $stdOutput -split "`n" | Where-Object { $_ -match "Échec|Failure|Error:" }
        foreach ($errorLine in $errorLines) {
            $testResults.Errors += @{
                Message = $errorLine.Trim()
                Source = "TestOutput"
            }
        }
    }
    
    if ($testResults.ExitCode -eq 0) {
        $testResults.Success = $true
        Write-Log "Tests exécutés avec succès (code de sortie: 0)" -Level "SUCCESS" -Color "Green"
    } else {
        Write-Log "Tests terminés avec code d'erreur: $($testResults.ExitCode)" -Level "ERROR" -Color "Red"
        
        # Capturer l'erreur générale
        $globalError = Capture-Error -TestName "GlobalTestFailure" `
            -ErrorMessage "Tests terminés avec code d'erreur $($testResults.ExitCode)" `
            -StackTrace $stdError `
            -TestData @{ ExitCode = $testResults.ExitCode; Output = $stdOutput }
        
        $testResults.Errors += @{
            ErrorId = $globalError.ErrorId
            Message = "Global test failure"
            Details = $globalError
        }
    }
    
} catch {
    $errorMessage = $_.Exception.Message
    $stackTrace = $_.Exception.StackTrace
    
    Write-Log "ERREUR CRITIQUE lors de l'exécution: $errorMessage" -Level "CRITICAL" -Color "Red"
    Write-Log "StackTrace: $stackTrace" -Level "ERROR" -Color "DarkRed"
    
    # Capturer l'erreur critique
    $criticalError = Capture-Error -TestName "CriticalExecutionError" `
        -ErrorMessage $errorMessage `
        -StackTrace $stackTrace `
        -TestData @{ Command = $testCommand; Time = Get-Date }
    
    $testResults.Errors += @{
        ErrorId = $criticalError.ErrorId
        Message = "Critical execution error"
        Details = $criticalError
    }
    
    $testResults.Success = $false
}

$endTime = Get-Date
$duration = $endTime - $startTime
$testResults.Duration = $duration.TotalSeconds

Write-Log ""
Write-Log "Tests exécutés en $($duration.TotalSeconds.ToString('0.00')) secondes" -Level "INFO" -Color "Green"

# Vérifier les résultats même en cas d'échec
$testDetails = @{
    Summary = @{
        Timestamp = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
        Category = $Category
        DurationSeconds = $duration.TotalSeconds
        Success = $testResults.Success
        ExitCode = $testResults.ExitCode
        TotalTests = 0
        Passed = 0
        Failed = 0
        Skipped = 0
    }
    Errors = $testResults.Errors
    Files = @{
        LogFile = $logFile
        ResultsFile = $resultsFile
        HtmlReport = $htmlReport
        JsonReport = $jsonReport
        TestOutput = $testOutputFile
    }
}

# Lire les résultats TRX s'ils existent
if (Test-Path $resultsFile) {
    try {
        [xml]$resultsXml = Get-Content $resultsFile -ErrorAction Stop
        
        $testDetails.Summary.TotalTests = [int]$resultsXml.TestRun.ResultSummary.Counters.total
        $testDetails.Summary.Passed = [int]$resultsXml.TestRun.ResultSummary.Counters.passed
        $testDetails.Summary.Failed = [int]$resultsXml.TestRun.ResultSummary.Counters.failed
        $testDetails.Summary.Skipped = [int]$resultsXml.TestRun.ResultSummary.Counters.skipped
        
        Write-Log "========================================" -Level "INFO" -Color "Cyan"
        Write-Log "RESULTATS DES TESTS:" -Level "INFO" -Color "Cyan"
        Write-Log "  Total:    $($testDetails.Summary.TotalTests)" -Level "INFO" -Color "White"
        Write-Log "  Passés:   $($testDetails.Summary.Passed) " -Level "INFO" -Color "Green"
        Write-Log "  Échoués:  $($testDetails.Summary.Failed) " -Level "INFO" -Color "Red"
        Write-Log "  Ignorés:  $($testDetails.Summary.Skipped) " -Level "INFO" -Color "Yellow"
        Write-Log "========================================" -Level "INFO" -Color "Cyan"
        
        # Capturer les détails des tests échoués
        $failedTests = @()
        $failedNodes = $resultsXml.SelectNodes("//UnitTestResult[@outcome='Failed']")
        
        foreach ($test in $failedNodes) {
            $testName = $test.testName
            $message = $test.Output.ErrorInfo.Message
            $stackTrace = $test.Output.ErrorInfo.StackTrace
            
            Write-Log "  • $testName" -Level "ERROR" -Color "Red"
            
            if ($message) {
                Write-Log "    Message: $message" -Level "ERROR" -Color "DarkRed"
                
                # Capturer l'erreur pour le rapport
                $errorCapture = Capture-Error -TestName $testName `
                    -ErrorMessage $message `
                    -StackTrace $stackTrace `
                    -TestData @{ TestId = $test.testId }
                
                $failedTests += @{
                    TestName = $testName
                    Message = $message
                    StackTrace = $stackTrace
                    ErrorId = $errorCapture.ErrorId
                    Screenshot = $errorCapture.ScreenshotFile
                }
            }
        }
        
        $testDetails.FailedTests = $failedTests
        
        # Afficher les tests réussis
        if ($testDetails.Summary.Passed -gt 0) {
            Write-Log ""
            Write-Log "TESTS REUSSIS: $($testDetails.Summary.Passed)" -Level "SUCCESS" -Color "Green"
        }
        
    } catch {
        Write-Log "Erreur lors de l'analyse du fichier TRX: $_" -Level "ERROR" -Color "Red"
        $testDetails.ParseError = $_.Exception.Message
    }
} else {
    Write-Log "AUCUN FICHIER DE RESULTATS GENERE" -Level "WARNING" -Color "Red"
    Write-Log "Vérifiez que les tests existent et compilent correctement." -Level "INFO" -Color "Yellow"
}

# Générer un rapport HTML complet
Write-Log ""
Write-Log "Generation des rapports..." -Level "INFO" -Color "Cyan"

# 1. Rapport JSON détaillé
$testDetails | ConvertTo-Json -Depth 10 | Out-File -FilePath $jsonReport -Encoding UTF8
Write-Log "Rapport JSON genere: $jsonReport" -Level "INFO" -Color "Green"

# 2. Rapport HTML amélioré
$htmlContent = Generate-HtmlReport -TestDetails $testDetails
$htmlContent | Out-File -FilePath $htmlReport -Encoding UTF8
Write-Log "Rapport HTML genere: $htmlReport" -Level "INFO" -Color "Green"

# 3. Rapport texte simple
Generate-TextReport -TestDetails $testDetails -OutputPath "$reportsDir\SimpleReport_$timestamp.txt"

# 4. Générer un résumé exécutif
Generate-ExecutiveSummary -TestDetails $testDetails

Write-Log ""
Write-Log "Execution terminee a $(Get-Date -Format 'HH:mm:ss')" -Level "INFO" -Color "Green"
Write-Log "========================================" -Level "INFO" -Color "Cyan"

# Ouvrir le dossier des résultats si demandé
if ($OpenResults) {
    Write-Log "Ouverture du dossier des resultats..." -Level "INFO" -Color "Cyan"
    Start-Process $resultsDir
}

# Fonction pour générer le rapport HTML
function Generate-HtmlReport {
    param(
        [object]$TestDetails
    )
    
    $html = @"
<!DOCTYPE html>
<html lang='fr'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Rapport de Tests - $timestamp</title>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css">
    <style>
        * { box-sizing: border-box; }
        body { 
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; 
            margin: 0; 
            padding: 20px; 
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
        }
        .container { 
            max-width: 1200px; 
            margin: 0 auto; 
            background: white; 
            border-radius: 15px; 
            box-shadow: 0 10px 40px rgba(0,0,0,0.1); 
            overflow: hidden;
        }
        .header { 
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); 
            color: white; 
            padding: 30px; 
            text-align: center;
        }
        .header h1 { margin: 0; font-size: 2.5em; }
        .header .subtitle { font-size: 1.1em; opacity: 0.9; }
        .summary-cards { 
            display: grid; 
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); 
            gap: 20px; 
            padding: 20px;
        }
        .card { 
            background: white; 
            border-radius: 10px; 
            padding: 20px; 
            text-align: center; 
            box-shadow: 0 5px 15px rgba(0,0,0,0.05);
            border-top: 4px solid;
            transition: transform 0.3s ease;
        }
        .card:hover { transform: translateY(-5px); }
        .card.total { border-color: #3498db; }
        .card.passed { border-color: #2ecc71; }
        .card.failed { border-color: #e74c3c; }
        .card.skipped { border-color: #f39c12; }
        .card.error { border-color: #e67e22; }
        .card h2 { 
            font-size: 2.5em; 
            margin: 0; 
            color: #2c3e50; 
        }
        .card p { 
            margin: 10px 0 0; 
            color: #7f8c8d; 
            font-weight: 600;
        }
        .content { padding: 20px; }
        table { 
            width: 100%; 
            border-collapse: collapse; 
            margin-top: 20px;
            border-radius: 10px;
            overflow: hidden;
            box-shadow: 0 5px 15px rgba(0,0,0,0.05);
        }
        th, td { 
            padding: 15px; 
            text-align: left; 
            border-bottom: 1px solid #ecf0f1;
        }
        th { 
            background: #34495e; 
            color: white; 
            font-weight: 600;
        }
        tr:hover { background: #f8f9fa; }
        .passed-row { border-left: 4px solid #2ecc71; }
        .failed-row { border-left: 4px solid #e74c3c; }
        .skipped-row { border-left: 4px solid #f39c12; }
        .error-row { border-left: 4px solid #e67e22; }
        .badge { 
            padding: 5px 10px; 
            border-radius: 20px; 
            font-size: 0.8em; 
            font-weight: bold;
        }
        .badge-success { background: #d4edda; color: #155724; }
        .badge-danger { background: #f8d7da; color: #721c24; }
        .badge-warning { background: #fff3cd; color: #856404; }
        .error-details { 
            background: #f8f9fa; 
            border-radius: 5px; 
            padding: 15px; 
            margin: 10px 0;
            border-left: 4px solid #e74c3c;
        }
        .screenshot-link { 
            color: #3498db; 
            text-decoration: none;
            display: inline-flex;
            align-items: center;
            gap: 5px;
        }
        .screenshot-link:hover { text-decoration: underline; }
        .footer { 
            text-align: center; 
            padding: 20px; 
            color: #7f8c8d; 
            border-top: 1px solid #ecf0f1;
            font-size: 0.9em;
        }
        .status-icon { margin-right: 8px; }
        .progress-bar { 
            height: 10px; 
            background: #ecf0f1; 
            border-radius: 5px; 
            overflow: hidden; 
            margin-top: 10px;
        }
        .progress-fill { 
            height: 100%; 
            background: #2ecc71; 
            border-radius: 5px;
            transition: width 0.5s ease;
        }
        .section-title { 
            color: #2c3e50; 
            border-bottom: 2px solid #ecf0f1; 
            padding-bottom: 10px; 
            margin-top: 30px;
        }
        .environment-info { 
            background: #f8f9fa; 
            border-radius: 10px; 
            padding: 15px; 
            margin: 20px 0;
            font-size: 0.9em;
        }
        .chip { 
            display: inline-block; 
            padding: 5px 15px; 
            background: #e0e0e0; 
            border-radius: 25px; 
            margin: 5px;
            font-size: 0.9em;
        }
    </style>
</head>
<body>
    <div class="container">
        <div class="header">
            <h1><i class="fas fa-chart-bar"></i> Rapport de Tests</h1>
            <div class="subtitle">Généré le $($testDetails.Summary.Timestamp) | Catégorie: $($testDetails.Summary.Category)</div>
        </div>
        
        <div class="summary-cards">
            <div class="card total">
                <h2>$($testDetails.Summary.TotalTests)</h2>
                <p><i class="fas fa-clipboard-list"></i> Total</p>
            </div>
            <div class="card passed">
                <h2>$($testDetails.Summary.Passed)</h2>
                <p><i class="fas fa-check-circle"></i> Passés</p>
            </div>
            <div class="card failed">
                <h2>$($testDetails.Summary.Failed)</h2>
                <p><i class="fas fa-times-circle"></i> Échoués</p>
            </div>
            <div class="card skipped">
                <h2>$($testDetails.Summary.Skipped)</h2>
                <p><i class="fas fa-forward"></i> Ignorés</p>
            </div>
            <div class="card error">
                <h2>$($testDetails.Errors.Count)</h2>
                <p><i class="fas fa-exclamation-triangle"></i> Erreurs</p>
            </div>
        </div>
        
        <div class="content">
            <h2 class="section-title"><i class="fas fa-chart-pie"></i> Statistiques</h2>
            
            <div style="display: flex; align-items: center; gap: 20px; margin-bottom: 20px;">
                <div style="flex: 1;">
                    <h3>Taux de réussite</h3>
                    <div class="progress-bar">
"@

    $successRate = 0
    if ($testDetails.Summary.TotalTests -gt 0) {
        $successRate = [math]::Round(($testDetails.Summary.Passed / $testDetails.Summary.TotalTests) * 100, 2)
    }
    
    $html += @"
                        <div class="progress-fill" style="width: ${successRate}%"></div>
                    </div>
                    <div style="margin-top: 10px; font-size: 1.2em; font-weight: bold; color: #2c3e50;">
                        ${successRate}% de réussite
                    </div>
                </div>
                <div style="flex: 1;">
                    <h3>Durée d'exécution</h3>
                    <div style="font-size: 2em; color: #3498db;">
                        $($testDetails.Summary.DurationSeconds.ToString('0.00'))s
                    </div>
                </div>
            </div>
            
            <div class="environment-info">
                <h3><i class="fas fa-server"></i> Environnement</h3>
                <p><strong>Machine:</strong> $env:COMPUTERNAME | <strong>Utilisateur:</strong> $env:USERNAME</p>
                <p><strong>Système:</strong> $([System.Environment]::OSVersion.VersionString)</p>
                <p><strong>Code de sortie:</strong> $($testDetails.Summary.ExitCode) | 
                   <strong>Succès:</strong> $(if($testDetails.Summary.Success){'✅'}else{'❌'})</p>
            </div>
            
            <h2 class="section-title"><i class="fas fa-exclamation-circle"></i> Erreurs et Échecs</h2>
"@

    if ($testDetails.FailedTests -and $testDetails.FailedTests.Count -gt 0) {
        $html += @"
            <p><strong>$($testDetails.FailedTests.Count) test(s) échoué(s):</strong></p>
            <table>
                <tr><th>Test</th><th>Message d'erreur</th><th>Screenshot</th></tr>
"@

        foreach ($failedTest in $testDetails.FailedTests) {
            $errorPreview = $failedTest.Message
            if ($errorPreview.Length -gt 100) {
                $errorPreview = $errorPreview.Substring(0, 100) + "..."
            }
            
            $html += @"
                <tr class="failed-row">
                    <td><strong>$($failedTest.TestName)</strong></td>
                    <td>$errorPreview</td>
                    <td>
                        <a href="../Screenshots/$(Split-Path $failedTest.Screenshot -Leaf)" 
                           class="screenshot-link" target="_blank">
                           <i class="fas fa-camera"></i> Capturer
                        </a>
                    </td>
                </tr>
"@
        }
        
        $html += @"
            </table>
"@
    } else {
        $html += @"
            <div style="text-align: center; padding: 40px; color: #2ecc71;">
                <i class="fas fa-check-circle" style="font-size: 3em;"></i>
                <h3>Aucun test échoué</h3>
                <p>Tous les tests ont réussi !</p>
            </div>
"@
    }
    
    if ($testDetails.Errors -and $testDetails.Errors.Count -gt 0) {
        $html += @"
            <h3 style="color: #e74c3c; margin-top: 30px;">
                <i class="fas fa-exclamation-triangle"></i> Erreurs d'exécution
            </h3>
"@

        foreach ($error in $testDetails.Errors) {
            $html += @"
            <div class="error-details">
                <h4>$($error.Message)</h4>
                <p><small>ID: $($error.Details.ErrorId)</small></p>
                <a href="../Errors/$(Split-Path $error.Details.ErrorFile -Leaf)" 
                   class="screenshot-link">
                   <i class="fas fa-file-alt"></i> Voir les détails
                </a>
            </div>
"@
        }
    }
    
    $html += @"
            
            <h2 class="section-title"><i class="fas fa-info-circle"></i> Informations supplémentaires</h2>
            <div style="display: flex; flex-wrap: wrap; gap: 10px;">
                <span class="chip"><i class="fas fa-file-alt"></i> Log: $(Split-Path $testDetails.Files.LogFile -Leaf)</span>
                <span class="chip"><i class="fas fa-file-alt"></i> Résultats: $(Split-Path $testDetails.Files.ResultsFile -Leaf)</span>
                <span class="chip"><i class="fas fa-camera"></i> Screenshots: $((Get-ChildItem $screenshotsDir -Filter *.json | Measure-Object).Count)</span>
                <span class="chip"><i class="fas fa-bug"></i> Erreurs: $((Get-ChildItem $errorsDir -Recurse -Filter *.json | Measure-Object).Count)</span>
            </div>
        </div>
        
        <div class="footer">
            <p>Rapport généré automatiquement par RunTests.ps1</p>
            <p><small>© $(Get-Date -Format 'yyyy') - ProjetExamen Tests Unitaires</small></p>
        </div>
    </div>
</body>
</html>
"@

    return $html
}

# Fonction pour générer un rapport texte
function Generate-TextReport {
    param(
        [object]$TestDetails,
        [string]$OutputPath
    )
    
    $textReport = @"
========================================
       RAPPORT DE TESTS - PROJETEXAMEN
========================================
Date: $($testDetails.Summary.Timestamp)
Catégorie: $($testDetails.Summary.Category)
Durée: $($testDetails.Summary.DurationSeconds.ToString('0.00')) secondes
Succès: $(if($testDetails.Summary.Success){'OUI'}else{'NON'})
Code de sortie: $($testDetails.Summary.ExitCode)

RÉSUMÉ DES TESTS
================
Total:    $($testDetails.Summary.TotalTests)
Passés:   $($testDetails.Summary.Passed)
Échoués:  $($testDetails.Summary.Failed)
Ignorés:  $($testDetails.Summary.Skipped)
Taux de réussite: $(if($testDetails.Summary.TotalTests -gt 0){"$([math]::Round(($testDetails.Summary.Passed / $testDetails.Summary.TotalTests) * 100, 2))%"}else{"N/A"})

FICHIERS GÉNÉRÉS
================
Log: $($testDetails.Files.LogFile)
Résultats: $($testDetails.Files.ResultsFile)
Rapport HTML: $($testDetails.Files.HtmlReport)
Rapport JSON: $($testDetails.Files.JsonReport)
Sortie des tests: $($testDetails.Files.TestOutput)

ERREURS RENCONTRÉES
===================
"@

    if ($testDetails.Errors.Count -gt 0) {
        foreach ($error in $testDetails.Errors) {
            $textReport += @"
- $($error.Message)
  ID: $($error.Details.ErrorId)
  Fichier: $($error.Details.ErrorFile)
  
"@
        }
    } else {
        $textReport += "Aucune erreur d'exécution détectée.`n"
    }
    
    $textReport += @"
TESTS ÉCHOUÉS
=============
"@

    if ($testDetails.FailedTests -and $testDetails.FailedTests.Count -gt 0) {
        foreach ($failedTest in $testDetails.FailedTests) {
            $textReport += @"
- $($failedTest.TestName)
  Message: $($failedTest.Message)
  Screenshot: $($failedTest.Screenshot)
  
"@
        }
    } else {
        $textReport += "Aucun test échoué.`n"
    }
    
    $textReport += @"
ENVIRONNEMENT
=============
Machine: $env:COMPUTERNAME
Utilisateur: $env:USERNAME
Système: $([System.Environment]::OSVersion.VersionString)
PowerShell: $($PSVersionTable.PSVersion)
Répertoire: $(Get-Location)

RÉPERTOIRES CRÉÉS
================
- $resultsDir
  ├── $reportsDir
  ├── $screenshotsDir
  ├── $logsDir
  └── $errorsDir

========================================
    FIN DU RAPPORT - $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')
========================================
"@

    $textReport | Out-File -FilePath $OutputPath -Encoding UTF8
    Write-Log "Rapport texte généré: $OutputPath" -Level "INFO" -Color "Green"
}

# Fonction pour générer un résumé exécutif
function Generate-ExecutiveSummary {
    param(
        [object]$TestDetails
    )
    
    $summaryPath = "$reportsDir\ExecutiveSummary_$timestamp.md"
    
    $summary = @"
# Résumé Exécutif - Tests Unitaires

## 🎯 Vue d'ensemble
- **Date**: $($testDetails.Summary.Timestamp)
- **Catégorie**: $($testDetails.Summary.Category)
- **Durée**: $($testDetails.Summary.DurationSeconds.ToString('0.00')) secondes
- **Statut global**: $(if($testDetails.Summary.Success){'✅ SUCCÈS'}else{'❌ ÉCHEC'})

## 📊 Métriques clés
| Métrique | Valeur | État |
|----------|--------|------|
| Total tests | $($testDetails.Summary.TotalTests) | |
| Tests passés | $($testDetails.Summary.Passed) | $(if($testDetails.Summary.Passed -gt 0){'✅'}else{'❌'}) |
| Tests échoués | $($testDetails.Summary.Failed) | $(if($testDetails.Summary.Failed -gt 0){'⚠️'}else{'✅'}) |
| Tests ignorés | $($testDetails.Summary.Skipped) | $(if($testDetails.Summary.Skipped -gt 0){'🔸'}else{'✅'}) |
| Taux de réussite | $(if($testDetails.Summary.TotalTests -gt 0){"$([math]::Round(($testDetails.Summary.Passed / $testDetails.Summary.TotalTests) * 100, 2))%"}else{"N/A"}) | |

## ⚠️ Points d'attention
$(
    if ($testDetails.Summary.Failed -gt 0) {
        "- **$($testDetails.Summary.Failed) test(s) échoué(s)** nécessitent une investigation"
    } else {
        "- Aucun test échoué"
    }
)
$(
    if ($testDetails.Errors.Count -gt 0) {
        "- **$($testDetails.Errors.Count) erreur(s) d'exécution** détectée(s)"
    } else {
        "- Aucune erreur d'exécution"
    }
)

## 📁 Artifacts générés
1. **Rapport HTML**: $(Split-Path $htmlReport -Leaf)
2. **Rapport JSON**: $(Split-Path $jsonReport -Leaf)
3. **Logs détaillés**: $(Split-Path $logFile -Leaf)
4. **Screenshots**: $((Get-ChildItem $screenshotsDir -Filter *.json | Measure-Object).Count) fichier(s)
5. **Erreurs capturées**: $((Get-ChildItem $errorsDir -Recurse -Filter *.json | Measure-Object).Count) fichier(s)

## 🚨 Actions recommandées
$(
    if ($testDetails.Summary.Failed -gt 0) {
        "1. Examiner les tests échoués dans le dossier Errors/"
        "2. Consulter les screenshots pour chaque échec"
        "3. Vérifier les logs détaillés pour diagnostiquer les problèmes"
    } else {
        "1. Aucune action immédiate nécessaire"
        "2. Les tests passent avec succès"
    }
)

## 📈 Prochaines étapes
- [ ] Réviser les tests échoués
- [ ] Mettre à jour le code si nécessaire
- [ ] Exécuter les tests de régression
- [ ] Documenter les corrections

---

*Rapport généré automatiquement le $(Get-Date -Format 'yyyy-MM-dd à HH:mm:ss')*
"@

    $summary | Out-File -FilePath $summaryPath -Encoding UTF8
    Write-Log "Résumé exécutif généré: $summaryPath" -Level "INFO" -Color "Green"
}

# Retourner le résultat pour d'autres scripts
return $testDetails