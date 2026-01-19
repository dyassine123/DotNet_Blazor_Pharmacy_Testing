using Microsoft.EntityFrameworkCore;
using ProjetExamen.Data;
using ProjetExamen.DTOs;
using ProjetExamen.Helpers;
using ProjetExamen.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Newtonsoft.Json;

namespace ProjetExamen.Services
{
    public class PrescriptionService : IPrescriptionService
    {
        private readonly ApplicationDbContext _db;
        private readonly IHttpContextAccessor _http;
        private readonly IAuditService _audit;
        private readonly IPrescriptionAuditService _prescriptionAuditService; // Add this

        public PrescriptionService(
            ApplicationDbContext db,
            IHttpContextAccessor http,
            IAuditService audit,
            IPrescriptionAuditService prescriptionAuditService) // Add to constructor
        {
            _db = db;
            _http = http;
            _audit = audit;
            _prescriptionAuditService = prescriptionAuditService;
        }

        private string? GetCurrentUserId()
        {
            return _http.HttpContext?.User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                   ?? _http.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        private async Task<int> ResolvePharmacistIdAsync()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                throw new InvalidOperationException("Cannot determine current user.");

            var pharmacist = await _db.Pharmacists.FirstOrDefaultAsync(p => p.UserId == userId);
            if (pharmacist == null)
                throw new InvalidOperationException("Pharmacist not found for current user.");

            return pharmacist.PharmacistId;
        }

        private async Task<Pharmacist> GetCurrentPharmacistAsync()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                throw new InvalidOperationException("Cannot determine current user.");

            var pharmacist = await _db.Pharmacists.FirstOrDefaultAsync(p => p.UserId == userId);
            if (pharmacist == null)
                throw new InvalidOperationException("Pharmacist not found for current user.");

            return pharmacist;
        }

        // -----------------------------
        // GET ALL
        // -----------------------------
        public async Task<IEnumerable<PrescriptionDTO>> GetAllAsync(int page, int pageSize, string? patientName = null)
        {
            var query = _db.Prescriptions
                .Include(p => p.Details).ThenInclude(d => d.Medication)
                .Include(p => p.Patient)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(patientName))
                query = query.Where(p => p.Patient.Nom.Contains(patientName) || p.Patient.Prenom.Contains(patientName));

            var list = await query
                .OrderByDescending(p => p.DatePrescription)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return list.Select(MapToDTO);
        }

        // -----------------------------
        // GET BY ID
        // -----------------------------
        public async Task<PrescriptionDTO?> GetByIdAsync(int id)
        {
            var p = await _db.Prescriptions
                .Include(x => x.Details).ThenInclude(d => d.Medication)
                .Include(x => x.Patient)
                .FirstOrDefaultAsync(x => x.PrescriptionId == id);

            if (p == null) return null;
            return MapToDTO(p);
        }

        // -----------------------------
        // CREATE
        // -----------------------------
        public async Task<PrescriptionDTO> CreateAsync(PrescriptionCreateDTO dto)
        {
            using var tx = await _db.Database.BeginTransactionAsync();

            var pharmacist = await GetCurrentPharmacistAsync();
            var pharmacistId = pharmacist.PharmacistId;

            // Validate details and stock
            if (dto.Details == null || !dto.Details.Any())
                throw new InvalidOperationException("Prescription must have at least one medication.");

            if (dto.DateExpiration < DateTime.UtcNow)
                throw new InvalidOperationException("La date d'expiration de la prescription ne peut pas être dans le passé.");

            var requested = dto.Details
                .GroupBy(d => d.MedicationId)
                .Select(g => new { MedicationId = g.Key, Quantity = g.Sum(x => x.Quantite) })
                .ToList();

            if (requested.Any(r => r.Quantity <= 0))
                throw new InvalidOperationException("Quantity must be greater than zero.");

            var meds = await _db.Medications.Where(m => requested.Select(r => r.MedicationId).Contains(m.MedicationId)).ToListAsync();
            if (meds.Count != requested.Count)
                throw new InvalidOperationException("One or more medications not found.");

            foreach (var r in requested)
            {
                var med = meds.First(m => m.MedicationId == r.MedicationId);
                
                // Fix ANOM-04: Prevent using expired medications
                if (med.DateExpiration < DateTime.UtcNow)
                    throw new InvalidOperationException($"Le médicament {med.Nom} est expiré (Date: {med.DateExpiration:dd/MM/yyyy}).");

                if (med.Stock < r.Quantity)
                    throw new InvalidOperationException($"{med.Nom} stock insufficient. Available: {med.Stock}, Required: {r.Quantity}");
            }

            // Deduct stock
            foreach (var r in requested)
            {
                var med = meds.First(m => m.MedicationId == r.MedicationId);
                med.Stock -= r.Quantity;

                _db.StockTransactions.Add(new StockTransaction
                {
                    MedicationId = med.MedicationId,
                    Date = DateTime.UtcNow,
                    Type = "Prescription-Create",
                    QuantityChanged = -r.Quantity,
                    Notes = "Prescription creation"
                });
            }

            var pres = new Prescription
            {
                PatientId = dto.PatientId,
                PharmacistId = pharmacistId,
                DatePrescription = DateTime.UtcNow,
                DateExpiration = dto.DateExpiration,
                Statut = dto.Statut ?? "Active",
                Details = dto.Details.Select(d => new PrescriptionDetail
                {
                    MedicationId = d.MedicationId,
                    Quantite = d.Quantite,
                    Posologie = d.Posologie,
                    Frequence = d.Frequence,
                    Duree = d.Duree
                }).ToList()
            };

            _db.Prescriptions.Add(pres);
            await _db.SaveChangesAsync();

            // Your existing audit (keep this)
            await _audit.LogAsync("Prescriptions", "Create", pres);

            // ADD Prescription-specific audit
            var auditCreateDto = new PrescriptionAuditCreateDTO
            {
                PrescriptionId = pres.PrescriptionId,
                Action = "CREATE",
                PharmacistId = pharmacistId,
                ChampsModifies = JsonConvert.SerializeObject(new
                {
                    CreatedAt = DateTime.UtcNow,
                    PatientId = dto.PatientId,
                    DateExpiration = dto.DateExpiration,
                    Statut = dto.Statut ?? "Active",
                    Medications = dto.Details.Select(d => new
                    {
                        d.MedicationId,
                        d.Quantite,
                        d.Posologie,
                        d.Frequence,
                        d.Duree
                    })
                }, Formatting.Indented)
            };

            await _prescriptionAuditService.AddAsync(auditCreateDto);

            await tx.CommitAsync();

            return await GetByIdAsync(pres.PrescriptionId) ?? throw new Exception("Failed to load created prescription");
        }

        // -----------------------------
        // UPDATE
        // -----------------------------
        public async Task<bool> UpdateAsync(int id, PrescriptionUpdateDTO dto)
        {
            using var tx = await _db.Database.BeginTransactionAsync();

            var pres = await _db.Prescriptions
                .Include(p => p.Details)
                .Include(p => p.Patient)
                .FirstOrDefaultAsync(p => p.PrescriptionId == id);

            if (pres == null) return false;

            var pharmacist = await GetCurrentPharmacistAsync();
            var pharmacistId = pharmacist.PharmacistId;

            // Track old values for BOTH audit systems
            var oldEntity = new Prescription
            {
                PatientId = pres.PatientId,
                PharmacistId = pres.PharmacistId,
                DatePrescription = pres.DatePrescription,
                DateExpiration = pres.DateExpiration,
                Statut = pres.Statut,
                Details = pres.Details.Select(d => new PrescriptionDetail
                {
                    MedicationId = d.MedicationId,
                    Quantite = d.Quantite,
                    Posologie = d.Posologie,
                    Frequence = d.Frequence,
                    Duree = d.Duree
                }).ToList()
            };

            // Capture old patient name for PrescriptionAuditHelper
            var oldPatient = await _db.Patients.FindAsync(pres.PatientId);
            var oldPatientName = oldPatient != null ? $"{oldPatient.Nom} {oldPatient.Prenom}" : "Unknown";

            var oldDetails = pres.Details.Select(d => new PrescriptionDetailDTO
            {
                MedicationId = d.MedicationId,
                Quantite = d.Quantite,
                Posologie = d.Posologie,
                Frequence = d.Frequence,
                Duree = d.Duree
            }).ToList();

            // Stock restore for old details
            var oldMap = pres.Details.GroupBy(d => d.MedicationId).ToDictionary(g => g.Key, g => g.Sum(d => d.Quantite));
            var newMap = dto.Details.GroupBy(d => d.MedicationId).ToDictionary(g => g.Key, g => g.Sum(d => d.Quantite));

            var medIds = oldMap.Keys.Union(newMap.Keys).ToList();
            var meds = await _db.Medications.Where(m => medIds.Contains(m.MedicationId)).ToListAsync();

            foreach (var kv in oldMap)
            {
                var med = meds.First(m => m.MedicationId == kv.Key);
                med.Stock += kv.Value;

                _db.StockTransactions.Add(new StockTransaction
                {
                    MedicationId = med.MedicationId,
                    Date = DateTime.UtcNow,
                    Type = "Update-Restore",
                    QuantityChanged = kv.Value,
                    Notes = $"Restore before prescription update {pres.PrescriptionId}"
                });
            }

            // Check stock and expiration for new quantities
            foreach (var kv in newMap)
            {
                var med = meds.First(m => m.MedicationId == kv.Key);

                // Fix ANOM-04: Prevent using expired medications
                if (med.DateExpiration < DateTime.UtcNow)
                    throw new InvalidOperationException($"Le médicament {med.Nom} est expiré (Date: {med.DateExpiration:dd/MM/yyyy}).");

                if (med.Stock < kv.Value)
                    throw new InvalidOperationException($"{med.Nom} stock insufficient. Available: {med.Stock}, Required: {kv.Value}");
            }

            // Deduct new quantities
            foreach (var kv in newMap)
            {
                var med = meds.First(m => m.MedicationId == kv.Key);
                med.Stock -= kv.Value;

                _db.StockTransactions.Add(new StockTransaction
                {
                    MedicationId = med.MedicationId,
                    Date = DateTime.UtcNow,
                    Type = "Update",
                    QuantityChanged = -kv.Value,
                    Notes = $"Prescription update {pres.PrescriptionId}"
                });
            }

            // Update prescription fields
            // Fix ANOM-05: Anti-Hijacking (Prevent changing patient)
            if (dto.PatientId != pres.PatientId)
                throw new InvalidOperationException("Changing the patient of a prescription is strictly forbidden.");
            
            // pres.PatientId = dto.PatientId; // Removed to prevent Hijacking
            if (dto.DateExpiration.HasValue)
            {
                // Add expiration check for update
                if (dto.DateExpiration.Value < DateTime.UtcNow)
                    throw new InvalidOperationException("La date d'expiration de la prescription ne peut pas être dans le passé.");
                pres.DateExpiration = dto.DateExpiration.Value;
            }
            if (!string.IsNullOrEmpty(dto.Statut)) pres.Statut = dto.Statut;
            pres.UpdatedAt = DateTime.UtcNow;

            // Update details
            pres.Details.Clear();
            pres.Details = dto.Details.Select(d => new PrescriptionDetail
            {
                MedicationId = d.MedicationId,
                Quantite = d.Quantite,
                Posologie = d.Posologie,
                Frequence = d.Frequence,
                Duree = d.Duree
            }).ToList();

            await _db.SaveChangesAsync();

            // Get new patient name for PrescriptionAuditHelper
            var newPatient = await _db.Patients.FindAsync(dto.PatientId);
            var newPatientName = newPatient != null ? $"{newPatient.Nom} {newPatient.Prenom}" : "Unknown";

            // Your existing audit (keep this)
            await _audit.LogPrescriptionUpdateAsync(oldEntity, pres, pharmacistId);

            // ADD Prescription-specific audit using PrescriptionAuditHelper
            var champsModifies = PrescriptionAuditHelper.ComputeDiffWithPrescription(
                pres: pres,
                dto: dto,
                oldPatientName: oldPatientName,
                newPatientName: newPatientName,
                oldDetails: oldDetails,
                newDetails: dto.Details,
                oldExpiration: oldEntity.DateExpiration,
                newExpiration: dto.DateExpiration,
                oldStatut: oldEntity.Statut,
                newStatut: dto.Statut ?? oldEntity.Statut
            );

            var auditUpdateDto = new PrescriptionAuditCreateDTO
            {
                PrescriptionId = pres.PrescriptionId,
                Action = "UPDATE",
                PharmacistId = pharmacistId,
                ChampsModifies = champsModifies
            };

            await _prescriptionAuditService.AddAsync(auditUpdateDto);

            await tx.CommitAsync();
            return true;
        }

        // -----------------------------
        // DELETE
        // -----------------------------
        public async Task<bool> DeleteAsync(int id)
        {
            await using var tx = await _db.Database.BeginTransactionAsync();

            var pharmacist = await GetCurrentPharmacistAsync();
            var pharmacistId = pharmacist.PharmacistId;

            var pres = await _db.Prescriptions
                .Include(p => p.Details)
                .Include(p => p.Patient)
                .FirstOrDefaultAsync(p => p.PrescriptionId == id);

            if (pres == null)
                return false;

            // ADD Prescription-specific audit BEFORE deletion
            var auditDeleteDto = new PrescriptionAuditCreateDTO
            {
                PrescriptionId = pres.PrescriptionId,
                Action = "DELETE",
                PharmacistId = pharmacistId,
                ChampsModifies = JsonConvert.SerializeObject(new
                {
                    DeletedAt = DateTime.UtcNow,
                    Patient = pres.Patient != null ? $"{pres.Patient.Nom} {pres.Patient.Prenom}" : "Unknown",
                    OriginalDate = pres.DatePrescription,
                    Status = pres.Statut,
                    Medications = pres.Details.Select(d => new
                    {
                        d.MedicationId,
                        d.Quantite,
                        d.Posologie,
                        d.Frequence,
                        d.Duree
                    })
                }, Formatting.Indented)
            };

            await _prescriptionAuditService.AddAsync(auditDeleteDto);

            var medicationIds = pres.Details.Select(d => d.MedicationId).ToList();

            var meds = await _db.Medications
                .Where(m => medicationIds.Contains(m.MedicationId))
                .ToListAsync();

            foreach (var detail in pres.Details)
            {
                var med = meds.First(m => m.MedicationId == detail.MedicationId);
                med.Stock += detail.Quantite;

                _db.StockTransactions.Add(new StockTransaction
                {
                    MedicationId = med.MedicationId,
                    Date = DateTime.UtcNow,
                    Type = "Delete",
                    QuantityChanged = detail.Quantite,
                    Notes = $"Restore from deleted prescription {pres.PrescriptionId}"
                });
            }

            // Clear prescription ID from prescription audits
            await _db.PrescriptionAudits
                .Where(a => a.PrescriptionId == id)
                .ExecuteUpdateAsync(a =>
                    a.SetProperty(x => x.PrescriptionId, (int?)null));

            _db.Prescriptions.Remove(pres);
            await _db.SaveChangesAsync();

            // Your existing audit (keep this)
            await _audit.LogAsync("Prescriptions", "Delete", pres);

            await tx.CommitAsync();
            return true;
        }

        // -----------------------------
        // Helper: Map entity to DTO
        // -----------------------------
        private static PrescriptionDTO MapToDTO(Prescription p)
        {
            return new PrescriptionDTO
            {
                PrescriptionId = p.PrescriptionId,
                PatientId = p.PatientId,
                PharmacistId = p.PharmacistId,
                DatePrescription = p.DatePrescription,
                DateExpiration = p.DateExpiration,
                Statut = p.Statut,
                Details = p.Details.Select(d => new PrescriptionDetailDTO
                {
                    MedicationId = d.MedicationId,
                    Quantite = d.Quantite,
                    Posologie = d.Posologie,
                    Frequence = d.Frequence,
                    Duree = d.Duree
                }).ToList()
            };
        }

        public async Task<IEnumerable<PrescriptionAuditDTO>> GetAuditHistoryAsync(int prescriptionId)
        {
            return await _prescriptionAuditService.GetByPrescriptionAsync(prescriptionId);
        }
    }
}