using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetExamen.Data;
using ProjetExamen.DTOs;

namespace ProjetExamen.Controllers
{
    [ApiController]
    [Route("api/analytics")]
    public class AnalyticsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public AnalyticsController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<object>> GetDashboard()
        {
            var topMedications = await _db.PrescriptionDetails
                .Include(d => d.Medication)
                .GroupBy(d => d.Medication.NomGenerique)
                .Select(g => new
                {
                    Name = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToListAsync();

            var dailyVisits = await _db.Patients
                .GroupBy(p => p.CreatedAt.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Visits = g.Count()
                })
                .OrderBy(x => x.Date)
                .ToListAsync();

            var stockTrend = await _db.StockTransactions
                .OrderBy(s => s.Date)
                .Select(s => new
                {
                    Date = s.Date,
                    QuantityUsed = s.QuantityChanged
                })
                .ToListAsync();

            var expiring = await _db.Medications
                .Where(m => m.DateExpiration <= DateTime.Now.AddDays(30))
                .Select(m => new
                {
                    Medication = m.NomGenerique,
                    DaysLeft = EF.Functions.DateDiffDay(DateTime.Now, m.DateExpiration)
                })
                .ToListAsync();

            return Ok(new
            {
                TopMedications = topMedications,
                DailyVisits = dailyVisits,
                StockTrend = stockTrend,
                ExpiringMedications = expiring
            });
        }
    }
}
