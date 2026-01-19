using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProjetExamen.Models;

namespace ProjetExamen.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(
            ApplicationDbContext db,
            UserManager<IdentityUser> userManager)
        {
            if (await db.Patients.AnyAsync())
                return;

            // =====================================================
            // 1️⃣ Pharmacists + Identity
            // =====================================================
            async Task<Pharmacist> CreatePharmacist(
                string email, string nom, string prenom, string phone)
            {
                var user = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(user, "Pharma@123");

                var pharmacist = new Pharmacist
                {
                    UserId = user.Id,
                    Nom = nom,
                    Prenom = prenom,
                    Telephone = phone,
                    DateInscription = DateTime.UtcNow.AddMonths(-6)
                };

                db.Pharmacists.Add(pharmacist);
                await db.SaveChangesAsync();
                return pharmacist;
            }

            var pharm1 = await CreatePharmacist("sami.benali@pharma.tn", "Ben Ali", "Sami", "22123456");
            var pharm2 = await CreatePharmacist("nour.trabelsi@pharma.tn", "Trabelsi", "Nour", "99112233");
            var pharm3 = await CreatePharmacist("amira.gharbia@pharma.tn", "Gharbia", "Amira", "55443322");

            // =====================================================
            // 2️⃣ Patients (real demographics)
            // =====================================================
            var patients = new[]
            {
                new Patient {
                    Nom="Khaled", Prenom="Amine", Sexe="M",
                    DateNaissance=new DateTime(1992,4,12),
                    Telephone="55123456", Email="amine.k@mail.com", Adresse="Tunis"
                },
                new Patient {
                    Nom="Salah", Prenom="Meriem", Sexe="F",
                    DateNaissance=new DateTime(1985,9,3),
                    Telephone="98111222", Email="meriem.s@mail.com", Adresse="Sfax"
                },
                new Patient {
                    Nom="Bouazizi", Prenom="Hatem", Sexe="M",
                    DateNaissance=new DateTime(1970,1,18),
                    Telephone="22334455", Email="hatem.b@mail.com", Adresse="Sousse"
                },
                new Patient {
                    Nom="Cherif", Prenom="Ines", Sexe="F",
                    DateNaissance=new DateTime(2000,6,25),
                    Telephone="90998877", Email="ines.c@mail.com", Adresse="Ariana"
                }
            };

            db.Patients.AddRange(patients);
            await db.SaveChangesAsync();

            // =====================================================
            // 3️⃣ Medications (real)
            // =====================================================
            var doliprane = new Medication
            {
                Nom = "Doliprane",
                NomGenerique = "Paracetamol",
                Fabricant = "Sanofi",
                Forme = "Comprimé",
                Dosage = "500mg",
                UnitéDosage = "mg",
                ClasseTherapeutique = "Antalgique",
                Stock = 1200,
                DateExpiration = DateTime.UtcNow.AddYears(2),
                Description = "Douleurs et fièvre"
            };

            var augmentin = new Medication
            {
                Nom = "Augmentin",
                NomGenerique = "Amoxicilline + Acide clavulanique",
                Fabricant = "GSK",
                Forme = "Comprimé",
                Dosage = "1g",
                UnitéDosage = "g",
                ClasseTherapeutique = "Antibiotique",
                Stock = 600,
                DateExpiration = DateTime.UtcNow.AddYears(1),
                Description = "Infections bactériennes"
            };

            var ventoline = new Medication
            {
                Nom = "Ventoline",
                NomGenerique = "Salbutamol",
                Fabricant = "GSK",
                Forme = "Inhalateur",
                Dosage = "100µg",
                UnitéDosage = "µg",
                ClasseTherapeutique = "Bronchodilatateur",
                Stock = 300,
                DateExpiration = DateTime.UtcNow.AddYears(1),
                Description = "Asthme"
            };

            var glucophage = new Medication
            {
                Nom = "Glucophage",
                NomGenerique = "Metformine",
                Fabricant = "Merck",
                Forme = "Comprimé",
                Dosage = "850mg",
                UnitéDosage = "mg",
                ClasseTherapeutique = "Antidiabétique",
                Stock = 800,
                DateExpiration = DateTime.UtcNow.AddYears(2),
                Description = "Diabète type 2"
            };

            db.Medications.AddRange(doliprane, augmentin, ventoline, glucophage);
            await db.SaveChangesAsync();

            // =====================================================
            // 4️⃣ Prescriptions (real cases)
            // =====================================================
            var pres1 = new Prescription
            {
                PatientId = patients[0].PatientId,
                PharmacistId = pharm1.PharmacistId,
                DatePrescription = DateTime.UtcNow.AddDays(-1),
                DateExpiration = DateTime.UtcNow.AddDays(7),
                Statut = "Active"
            };

            var pres2 = new Prescription
            {
                PatientId = patients[2].PatientId,
                PharmacistId = pharm2.PharmacistId,
                DatePrescription = DateTime.UtcNow.AddDays(-10),
                DateExpiration = DateTime.UtcNow.AddDays(20),
                Statut = "Active"
            };

            db.Prescriptions.AddRange(pres1, pres2);
            await db.SaveChangesAsync();

            // =====================================================
            // 5️⃣ Prescription Details (clinically correct)
            // =====================================================
            db.PrescriptionDetails.AddRange(
                new PrescriptionDetail
                {
                    PrescriptionId = pres1.PrescriptionId,
                    MedicationId = doliprane.MedicationId,
                    Quantite = 2,
                    Posologie = "1 comprimé matin et soir",
                    Frequence = 2,
                    Duree = 5
                },
                new PrescriptionDetail
                {
                    PrescriptionId = pres1.PrescriptionId,
                    MedicationId = augmentin.MedicationId,
                    Quantite = 1,
                    Posologie = "1 comprimé toutes les 12h",
                    Frequence = 2,
                    Duree = 7
                },
                new PrescriptionDetail
                {
                    PrescriptionId = pres2.PrescriptionId,
                    MedicationId = glucophage.MedicationId,
                    Quantite = 1,
                    Posologie = "1 comprimé après repas",
                    Frequence = 2,
                    Duree = 30
                }
            );

            // =====================================================
            // 6️⃣ Tracking & Stock
            // =====================================================
            db.MedicationTrackings.Add(new MedicationTracking
            {
                PatientId = patients[0].PatientId,
                MedicationId = augmentin.MedicationId,
                DateDebut = DateTime.UtcNow.AddDays(-1),
                Statut = "En cours"
            });

            db.StockTransactions.AddRange(
                new StockTransaction
                {
                    MedicationId = augmentin.MedicationId,
                    QuantityChanged = -30,
                    Type = "REMOVE",
                    Notes = "Prescription délivrée"
                },
                new StockTransaction
                {
                    MedicationId = doliprane.MedicationId,
                    QuantityChanged = 200,
                    Type = "ADD",
                    Notes = "Réapprovisionnement fournisseur"
                }
            );

            // =====================================================
            // 7️⃣ Audits (real actions)
            // =====================================================
            db.PrescriptionAudits.Add(new PrescriptionAudit
            {
                PrescriptionId = pres1.PrescriptionId,
                Action = "CREATE",
                PharmacistId = pharm1.PharmacistId,
                ChampsModifies = "Initial prescription"
            });

            db.AuditLogs.Add(new AuditLog
            {
                TableName = "Prescriptions",
                Action = "CREATE",
                PharmacistId = pharm1.PharmacistId,
                PharmacistName = "Ben Ali Sami",
                AuditData = "{\"statut\":\"Active\"}",
                Timestamp = DateTime.UtcNow
            });

            await db.SaveChangesAsync();
        }
    }
}
