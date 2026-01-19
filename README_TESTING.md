# 🧪 Guide de Test & Qualité Logiciel - Projet Examen

Ce document détaille l'infrastructure de test mise en place conformément au **Guideline du Projet**.

## 📂 Structure du Projet
```
ProjetExamen/
├── 🏭 ProjetExamen/                # Application Principale (SUT)
├── 🧪 ProjetExamen.Tests.Unit/     # Tests Unitaires Backend (Services, Logique)
├── 🔌 ProjetExamen.Tests.Integration/ # Tests d'Intégration (API, Base de données)
├── 🎭 ProjetExamen.Tests.System/   # Tests Système E2E (Playwright + POM)
├── 🖥️ ProjetExamen.Tests.Frontend/ # Tests Unitaires Frontend (bUnit)
├── ⏱️ ProjetExamen.Tests.Performance/ # Tests Non-Fonctionnels (Performance)
└── 📊 TestResults/                 # Artefacts de Test
    ├── 📝 StaticAnalysis/          # Rapports d'analyse statique & Revues de code
    ├── 📈 Reports/                 # Rapports d'exécution
    └── 🔍 Traceability/            # Preuves & Captures d'écran
```

## 🚀 Comment Exécuter les Tests

### 1. Tests Unitaires (Backend)
Vérifient la logique métier isolée (Services).
```bash
dotnet test ProjetExamen.Tests.Unit
```

### 2. Tests d'Intégration
Vérifient les interactions entre contrôleurs et base de données.
```bash
dotnet test ProjetExamen.Tests.Integration
```

### 3. Tests Système (Bonus Playwright) 🌟
Tests de bout en bout simulant un utilisateur réel sur navigateur.
**Prérequis** : L'application doit être lancée ou configurée via `WebApplicationFactory`.
```bash
# Installer les navigateurs Playwright (une seule fois)
pwsh ProjetExamen.Tests.System/bin/Debug/net8.0/playwright.ps1 install

# Lancer les tests
dotnet test ProjetExamen.Tests.System
```

### 4. Tests Frontend
Tests des composants Blazor.
```bash
dotnet test ProjetExamen.Tests.Frontend
```

### 5. Tests de Performance
Vérifient les temps de réponse.
```bash
dotnet test ProjetExamen.Tests.Performance
```

## 📋 Qualité & Traceabilité

### Analyse Statique
- Utilisez le modèle `TestResults/StaticAnalysis/CodeReviewTemplate.md` pour vos revues de code.
- Les rapports d'outils (SonarLint/StyleCop) doivent être déposés dans `TestResults/Reports`.

### Traçabilité
Chaque test doit être lié à une exigence. Les preuves (screenshots) sont sauvegardées dans `TestResults/Traceability`.

---
*Généré par Antigravity pour conformité stricte au Guideline.*
