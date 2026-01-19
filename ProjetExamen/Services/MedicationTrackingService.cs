using Microsoft.EntityFrameworkCore;
using ProjetExamen.Data;
using ProjetExamen.DTOs;
using ProjetExamen.Models;

namespace ProjetExamen.Services
{
    public class MedicationTrackingService : IMedicationTrackingService
    {
        private readonly ApplicationDbContext _db;
        private readonly IAuditService _audit;

        public MedicationTrackingService(ApplicationDbContext db, IAuditService audit)
        {
            _db = db;
            _audit = audit;
        }

        // ------------------------------------------------------------
        // GET ALL (with pagination & optional filters)
        // ------------------------------------------------------------
        public async Task<IEnumerable<MedicationTrackingDTO>> GetAllAsync(int page = 1, int pageSize = 20, int? patientId = null, int? medicationId = null)
        {
            var q = _db.MedicationTrackings.AsQueryable();

            if (patientId.HasValue) q = q.Where(x => x.PatientId == patientId.Value);
            if (medicationId.HasValue) q = q.Where(x => x.MedicationId == medicationId.Value);

            return await q
                .OrderByDescending(x => x.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new MedicationTrackingDTO
                {
                    MedicationTrackingId = x.MedicationTrackingId,
                    PatientId = x.PatientId,
                    MedicationId = x.MedicationId,
                    DateDebut = x.DateDebut,
                    DateFin = x.DateFin,
                    Statut = x.Statut,
                    Remarques = x.Remarques,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt
                })
                .ToListAsync();
        }

        // ------------------------------------------------------------
        // GET BY ID
        // ------------------------------------------------------------
        public async Task<MedicationTrackingDTO?> GetByIdAsync(int id)
        {
            var x = await _db.MedicationTrackings.FindAsync(id);
            if (x == null) return null;

            return new MedicationTrackingDTO
            {
                MedicationTrackingId = x.MedicationTrackingId,
                PatientId = x.PatientId,
                MedicationId = x.MedicationId,
                DateDebut = x.DateDebut,
                DateFin = x.DateFin,
                Statut = x.Statut,
                Remarques = x.Remarques,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            };
        }

        // ------------------------------------------------------------
        // CREATE
        // ------------------------------------------------------------
        public async Task<MedicationTrackingDTO> CreateAsync(MedicationTrackingCreateDTO dto)
        {
            var m = new MedicationTracking
            {
                PatientId = dto.PatientId,
                MedicationId = dto.MedicationId,
                DateDebut = dto.DateDebut,
                DateFin = dto.DateFin,
                Statut = dto.Statut,
                Remarques = dto.Remarques,
                CreatedAt = DateTime.UtcNow
            };

            _db.MedicationTrackings.Add(m);
            await _db.SaveChangesAsync();

            // Audit
            await _audit.LogAsync("MedicationTrackings", "Create", m);

            return await GetByIdAsync(m.MedicationTrackingId) ?? throw new Exception("Failed to fetch created tracking");
        }

        // ------------------------------------------------------------
        // UPDATE
        // ------------------------------------------------------------
        public async Task<bool> UpdateAsync(int id, MedicationTrackingUpdateDTO dto)
        {
            var m = await _db.MedicationTrackings.FindAsync(id);
            if (m == null) return false;

            // Clone original values before updating
            var entry = _db.Entry(m);
            var originalValues = entry.OriginalValues.Clone();

            if (dto.DateFin.HasValue) m.DateFin = dto.DateFin;
            if (!string.IsNullOrWhiteSpace(dto.Statut)) m.Statut = dto.Statut!;
            if (!string.IsNullOrWhiteSpace(dto.Remarques)) m.Remarques = dto.Remarques!;
            m.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            // Audit update
            await _audit.LogUpdateAsync("MedicationTrackings", m, originalValues, _db);

            return true;
        }

        // ------------------------------------------------------------
        // DELETE
        // ------------------------------------------------------------
        public async Task<bool> DeleteAsync(int id)
        {
            var m = await _db.MedicationTrackings.FindAsync(id);
            if (m == null) return false;

            _db.MedicationTrackings.Remove(m);
            await _db.SaveChangesAsync();

            // Audit delete
            await _audit.LogAsync("MedicationTrackings", "Delete", m);

            return true;
        }
    }
}
