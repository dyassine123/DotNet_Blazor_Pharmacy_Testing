using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetExamen.Data;
using ProjetExamen.Models;

namespace ProjetExamen.Controllers
{
    [ApiController]
    [Route("api/logs")]
    [Authorize(Roles = "ADMIN")]
    public class AuditLogController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public AuditLogController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] string? tableName,
            [FromQuery] string? action,
            [FromQuery] string? pharmacist,
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _db.AuditLogs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(tableName))
                query = query.Where(a => EF.Functions.Like(a.TableName, $"%{tableName}%"));

            if (!string.IsNullOrWhiteSpace(action))
                query = query.Where(a => EF.Functions.Like(a.Action, $"%{action}%"));

            if (!string.IsNullOrWhiteSpace(pharmacist))
                query = query.Where(a => a.PharmacistName != null &&
                                         EF.Functions.Like(a.PharmacistName, $"%{pharmacist}%"));

            if (from.HasValue)
                query = query.Where(a => a.Timestamp >= from.Value);

            if (to.HasValue)
                query = query.Where(a => a.Timestamp <= to.Value);

            int totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(a => a.Timestamp)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                items,
                currentPage = page,
                pageSize,
                totalCount,
                totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            });
        }
    }
}
