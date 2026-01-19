using ProjetExamen.Data;
using ProjetExamen.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ProjetExamen.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _db;
        public DashboardService(ApplicationDbContext db) { _db = db; }

        public async Task<DashboardDto> GetDashboardAsync(int lowStockThreshold = 10, int topCount = 10)
        {
            var now = DateTime.UtcNow;
            var todayStart = now.Date;
            var monthStart = new DateTime(now.Year, now.Month, 1);

            var totalMedications = await _db.Medications.CountAsync();
            var totalPatients = await _db.Patients.CountAsync();

            var prescriptionsToday = await _db.Prescriptions
                .Where(p => p.DatePrescription >= todayStart)
                .CountAsync();

            var prescriptionsThisMonth = await _db.Prescriptions
                .Where(p => p.DatePrescription >= monthStart)
                .CountAsync();

            var lowStockQuery = _db.Medications
                .Where(m => m.Stock <= lowStockThreshold)
                .Select(m => new MedicationStockDTO { MedicationId = m.MedicationId, Nom = m.Nom, Stock = m.Stock });

            var lowStockList = await lowStockQuery.ToListAsync();
            var lowStockCount = lowStockList.Count;

            // Top medications by total quantity prescribed (sum of details)
            var topMeds = await _db.PrescriptionDetails
                .GroupBy(d => d.MedicationId)
                .Select(g => new { MedicationId = g.Key, Total = g.Sum(x => x.Quantite) })
                .OrderByDescending(x => x.Total)
                .Take(topCount)
                .Join(_db.Medications,
                      g => g.MedicationId,
                      m => m.MedicationId,
                      (g, m) => new TopMedicationDto
                      {
                          MedicationId = m.MedicationId,
                          Nom = m.Nom,
                          NomGenerique = m.NomGenerique,
                          TotalPrescribed = g.Total
                      })
                .ToListAsync();

            // Audit actions last 7 days
            var since = DateTime.UtcNow.AddDays(-7);
            var auditActionsCount = await _db.AuditLogs.Where(a => a.Timestamp >= since).CountAsync();

            var actionsByTable = await _db.AuditLogs
                .Where(a => a.Timestamp >= since)
                .GroupBy(a => a.TableName)
                .Select(g => new { Table = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToListAsync();

            return new DashboardDto
            {
                TotalMedications = totalMedications,
                TotalPatients = totalPatients,
                PrescriptionsToday = prescriptionsToday,
                PrescriptionsThisMonth = prescriptionsThisMonth,
                LowStockCount = lowStockCount,
                LowStock = lowStockList,
                TopMedications = topMeds,
                AuditActionsLast7Days = auditActionsCount,
                ActionsByTableLast7Days = actionsByTable.Select(x => new KeyValuePair<string, int>(x.Table, x.Count)).ToList()
            };
        }
    }
}