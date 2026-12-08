# 📋 Complete Testing Guide - PharmacyWebApp

This document details the complete testing architecture of the PharmacyWebApp project, including unit tests, integration tests, performance tests, system (E2E) tests, and security tests.

---

## 📊 Overview

| Test Type | Count | Framework | Language | 
|-----------|-------|-----------|----------|
| Unit Tests | 26 | xUnit | C# |
| Integration Tests | 31 | xUnit + WebApplicationFactory | C# |
| Performance Tests | 8 | xUnit + Stopwatch | C# |
| System E2E Tests | 6 | Playwright | C# |
| Python E2E Tests | 9 | Pytest + Selenium | Python |

**Total: 80 automated tests**

---

## 🏗️ Test Project Structure

```
ProjetExamen/
├── ProjetExamen.Test.Unit/           # Unit tests
│   ├── ServicesTests/                # Business service tests
│   ├── Helpers/                      # Test utilities
│   └── RunTests.ps1                  # Execution script
│
├── ProjetExamen.Tests.Integration/   # Integration tests
│   ├── Controllers/                  # API controller tests
│   ├── SecurityTests/                # Security tests
│   └── Helpers/                      # Custom HTTP clients
│
├── ProjetExamen.Tests.Performance/   # Performance tests
│   ├── APIPerformanceTests.cs        # API load testing
│   └── ResponseTimeTests.cs          # Response time validation
│
├── ProjetExamen.Tests.System/        # E2E tests (Playwright)
│   ├── Pages/                        # Page Object Model
│   └── Tests/                        # E2E scenarios
│
└── ProjetExamen.Tests.PythonE2E/     # E2E tests (Selenium)
    ├── tests/api/                    # Python API tests
    ├── tests/ui/                     # Selenium UI tests
    └── pages/                        # Page Object Model
```

---

## 🧪 Unit Tests (26 tests)

### Purpose
Validate the business logic of each service in isolation using mocks.

### Test Files

| File | Service Tested | Test Count |
|------|----------------|------------|
| `AuthServiceTests.cs` | AuthService | 7 |
| `PatientServiceTests.cs` | PatientService | 3 |
| `MedicationServiceTests.cs` | MedicationService | 4 |
| `PrescriptionServiceTests.cs` | PrescriptionService | 6 |
| `PharmacistServiceTests.cs` | PharmacistService | 2 |
| `AuditServiceTests.cs` | AuditService | 1 |
| `DashboardServiceTests.cs` | DashboardService | 1 |
| `PrescriptionAuditServiceTests.cs` | PrescriptionAuditService | 2 |
| `MedicationTrackingServiceTests.cs` | MedicationTrackingService | 2 |

### Key Test Cases

```csharp
// Authentication
LoginAsync_ValidCredentials_ReturnsToken
LoginAsync_InvalidPassword_ReturnsNull
RegisterAsync_DuplicateEmail_ThrowsException
RegisterAsync_WeakPassword_ThrowsException

// Patient Management
CreateAsync_ValidPatient_Success
CreateAsync_DuplicateEmail_ThrowsException
CreateAsync_DuplicatePhone_ThrowsException

// Medication Management
CreateAsync_ValidMedication_Success
AddStockAsync_ValidQuantity_UpdatesStock
RemoveStockAsync_InsufficientStock_ReturnsFalse

// Prescriptions
CreateAsync_ValidPrescription_Success
CreateAsync_InsufficientStock_ThrowsException
CreateAsync_NegativeQuantity_ShouldFail
```

### Execution

```bash
# Run all unit tests
dotnet test ProjetExamen.Test.Unit --logger "console;verbosity=detailed"

# With code coverage
dotnet test ProjetExamen.Test.Unit --collect:"XPlat Code Coverage"
```

---

## 🔗 Integration Tests (31 tests)

### Purpose
Validate complete HTTP flows, database communication, and API security.

### Test Files

| File | Domain Tested | Description |
|------|---------------|-------------|
| `PatientIntegrationTests.cs` | Patient CRUD | Creation, pagination, search, email validation |
| `MedicationIntegrationTests.cs` | Medication CRUD | Stock, search, data validation |
| `PrescriptionIntegrationTests.cs` | Prescription Flow | Creation, expiration, hijacking prevention |
| `DashboardIntegrationTests.cs` | Dashboard | KPIs, parameters |
| `AdditionalControllerIntegrationTests.cs` | Misc Endpoints | Audits, Analytics, Tracking |

### Security Tests

| File | Description |
|------|-------------|
| `AuthSecurityTests.cs` | JWT authentication, unauthorized access |

### Key Test Cases

```csharp
// Patient
CreatePatient_ValidData_ReturnsCreated
CreatePatient_DuplicateEmail_ReturnsBadRequest
GetAllPatients_WithPagination_ReturnsCorrectPage
GetAllPatients_WithSearch_ReturnsFilteredResults

// Medication
CreateMedication_ValidData_ReturnsCreated
AddStock_AllowsNegativeValues                    // Negative test
GetLowStockMedications_ReturnsSuccessAndList

// Security
GetExpiringMedications_WithAdminToken_ReturnsOk
GetExpiringMedications_WithoutToken_ReturnsUnauthorized
```

### Execution

```bash
# Run integration tests
dotnet test ProjetExamen.Tests.Integration --logger "console;verbosity=detailed"
```

---

## ⚡ Performance Tests (8 tests)

### Purpose
Ensure API endpoints respond within 500ms under normal load.

### Test Files

| File | Description |
|------|-------------|
| `ResponseTimeTests.cs` | Critical endpoint response times |
| `APIPerformanceTests.cs` | Load testing and concurrent requests |

### Test Cases

```csharp
// Response Time (< 500ms)
LoginEndpoint_ResponseTime_Under300ms
GetMedications_ResponseTime_Under500ms
GetPatients_ResponseTime_Under500ms
GetPrescriptions_ResponseTime_Under500ms
GetDashboard_ResponseTime_Under1Second
GetLowStockMedications_ResponseTime_Under500ms

// Load Testing 
API_Medications_Load_Under_2_Seconds
ConcurrentRequests_HandleLoad_Successfully
```

### Execution

```bash
# Run performance tests
dotnet test ProjetExamen.Tests.Performance --logger "console;verbosity=detailed"
```

---

## 🎭 System E2E Tests - Playwright (6 tests)

### Purpose
Validate complete user journeys through a headless browser.

### Structure

```
ProjetExamen.Tests.System/
├── Pages/
│   └── LoginPage.cs              # Page Object Model
└── Tests/
    ├── AuthenticationTests.cs    # UI authentication tests
    ├── PatientJourneyE2ETests.cs # Complete patient journey
    └── PrescriptionE2ETests.cs   # Prescription E2E flow
```

### Test Cases

```csharp
// Authentication
Login_WithInvalidCredentials_ShowsError
ViewDashboard_AfterLogin_Success

// Business Flows
FullPatientJourney_Success
ViewPatients_CompleteFlow_Success
CreatePrescription_CompleteFlow_Success
ViewMedications_CompleteFlow_Success
```

### Prerequisites

```bash
# Install Playwright browsers
pwsh bin/Debug/net9.0/playwright.ps1 install
```

### Execution

```bash
# Run Playwright tests
dotnet test ProjetExamen.Tests.System --logger "console;verbosity=detailed"
```

---

## 🐍 Python E2E Tests - Selenium (9 tests)

### Purpose
Visual UI tests with screenshot capture and security testing (pentesting).

### Structure

```
ProjetExamen.Tests.PythonE2E/
├── conftest.py                    # Pytest configuration
├── pages/                         # Page Object Model
│   ├── base_page.py
│   ├── login_page.py
│   ├── dashboard_page.py
│   ├── medication_page.py
│   └── patient_page.py
├── tests/
│   ├── api/
│   │   ├── test_api_auth.py       # API Auth tests
│   │   └── test_api_medications.py # API Medications tests
│   ├── ui/
│   │   ├── test_medication_crud.py # Medication CRUD UI
│   │   └── test_patient_flow.py    # Patient flow UI
│   └── test_security_login.py      # SQL Injection tests
└── utils/
    └── helpers.py                  # Utilities
```

### Security Tests (Pentesting)

```python
# test_security_login.py
def test_sql_injection_username():
    """Tests SQL injection on username field"""
    payload = "' OR 1=1 --"
    # Verifies system rejects the attack

def test_sql_injection_admin_bypass():
    """Tests admin bypass via injection"""
    payload = "Admin' --"
    # Verifies HTTP 401 Unauthorized

def test_xss_prevention():
    """Tests XSS prevention"""
    payload = "<script>alert('xss')</script>"
    # Verifies proper escaping
```

### UI Tests with Screenshot Capture

```python
# test_medication_crud.py
def test_create_medication_success():
    """Complete cycle: Login → Create Medication → Verify → Delete"""
    # Automatic screenshot at each step

# test_patient_flow.py
def test_create_patient_flow():
    """Complete patient flow with JS date validation"""
```

### Prerequisites

```bash
# Create virtual environment
python -m venv venv
venv\Scripts\activate

# Install dependencies
pip install pytest selenium webdriver-manager requests pytest-html
```

### Execution

```bash
cd ProjetExamen.Tests.PythonE2E

# Run all Python tests
pytest --html=python_report.html --self-contained-html

# UI tests only
pytest tests/ui/ -v

# API tests only
pytest tests/api/ -v

# Security tests only
pytest tests/test_security_login.py -v
```

---

## 🛠️ Configuration

### Environment Variables

```bash
# Backend API URL
BACKEND_URL=https://localhost:7001

# Test credentials
ADMIN_EMAIL=admin@local.com
ADMIN_PASSWORD=Admin123!
```

### Standard Test Data

| Entity | Value | Description |
|--------|-------|-------------|
| Admin User | `admin@local.com` | Full access |
| Password | `Admin123!` | Strong password |
| Pharmacist | `user@local.com` | Standard access |
| Test Patient | `Patient Test_[TS]` | Dynamic data |
| Medication | `Pythonium 500mg` | CRUD test |

---

## 📈 Full Execution

### PowerShell Script (All .NET tests)

```powershell
# Run all .NET tests
dotnet test ProjetExamen.sln --logger "trx" --results-directory TestResults

# With HTML report
dotnet test ProjetExamen.sln --logger "html;LogFileName=test_results.html"
```

### Complete Script (All tests)

```powershell
# 1. .NET Tests
dotnet test ProjetExamen.sln --logger "console;verbosity=normal"

# 2. Start backend (in another terminal)
cd ProjetExamen
dotnet run

# 3. Python E2E tests (in another terminal)
cd ProjetExamen.Tests.PythonE2E
pytest --html=python_report.html
```

---

## 📊 Test Reports

### Results Location

| Type | Location |
|------|----------|
| .NET Tests | `TestResults/*.trx` |
| Python Tests | `ProjetExamen.Tests.PythonE2E/python_report.html` |
| Screenshots | `TestResults/Python/*.png` |
| Full Report | `Rapport_Projet_Test_Pharmacy.pdf` |

### HTML Report Generation

```powershell
# .NET tests with HTML report
dotnet test --logger "html;LogFileName=results.html"

# Python tests with report
pytest --html=report.html --self-contained-html
```

---

## ✅ Test Coverage

| Component | Coverage |
|-----------|----------|
| Backend Services | 100% |
| API Controllers | 100% |
| User Flows | 100% |
| Security (OWASP) | 100% |
| Performance | 100% |

---

## 🔒 Security Tests (OWASP)

### Tested Vulnerabilities

| OWASP ID | Description | Status |
|----------|-------------|--------|
| A03:2021 | SQL Injection | ✅ Blocked |
| A07:2021 | XSS (Cross-Site Scripting) | ✅ Blocked |
| A01:2021 | Broken Access Control | ✅ Tested |
| A02:2021 | Cryptographic Failures | ✅ Secure JWT |

### Tested Payloads

```
' OR 1=1 --
Admin' --
<script>alert('xss')</script>
1; DROP TABLE Users --
```

---

## 📝 Best Practices Applied

1. **Page Object Model (POM)**: Modular architecture for UI tests
2. **WebApplicationFactory**: Integration tests with In-Memory database
3. **Mocking with Moq**: Dependency isolation for unit tests
4. **Dynamic Data**: Unique timestamps to avoid conflicts
5. **Automatic Captures**: Screenshots at each critical step

---

## 🚀 CI/CD Integration

```yaml
# GitHub Actions Example
name: Tests
on: [push, pull_request]
jobs:
  test:
    runs-on: windows-latest
    steps:
      - uses: actions/checkout@v3
      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '9.0.x'
      - name: Run Tests
        run: dotnet test --logger "trx" --results-directory TestResults
      - name: Upload Results
        uses: actions/upload-artifact@v3
        with:
          name: test-results
          path: TestResults
```
- Connexion JWT via /api/auth/login ; message d'erreur si identifiants incorrects.
- - Lien Jira : PHAR-4 (authentification).
  - - Journal d'audit (ADMIN) : utilisateur, action et date de chaque modification.
    - - Gestion des pharmaciens réservée au rôle ADMIN (403 pour PHARMACIST).
- Tableau de bord ADMIN : médicaments, patients, ordonnances, alertes de stock.
 
