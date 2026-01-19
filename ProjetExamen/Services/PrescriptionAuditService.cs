using Microsoft.EntityFrameworkCore;
using ProjetExamen.Data;
using ProjetExamen.DTOs;
using ProjetExamen.Models;

namespace ProjetExamen.Services
{
    public class PrescriptionAuditService : IPrescriptionAuditService
    {
        private readonly ApplicationDbContext _db;

        public PrescriptionAuditService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<PrescriptionAuditDTO>> GetByPrescriptionAsync(int prescriptionId)
        {
            return await _db.PrescriptionAudits
                .Where(a => a.PrescriptionId == prescriptionId)
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new PrescriptionAuditDTO
                {
                    AuditId = a.AuditId,
                    PrescriptionId = a.PrescriptionId ?? 0,
                    Action = a.Action,
                    PharmacistId = a.PharmacistId ?? 0,
                    ChampsModifies = a.ChampsModifies,
                    CreatedAt = a.CreatedAt
                }).ToListAsync();
        }

        public async Task AddAsync(PrescriptionAuditCreateDTO dto)
        {
            var audit = new PrescriptionAudit
            {
                PrescriptionId = dto.PrescriptionId,
                Action = dto.Action,
                PharmacistId = dto.PharmacistId,
                ChampsModifies = dto.ChampsModifies,
                CreatedAt = DateTime.UtcNow
            };

            _db.PrescriptionAudits.Add(audit);
            await _db.SaveChangesAsync();
        }
    }
}
