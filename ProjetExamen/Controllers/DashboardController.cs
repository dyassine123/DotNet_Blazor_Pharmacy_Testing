using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjetExamen.Services;

namespace ProjetExamen.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _svc;
        public DashboardController(IDashboardService svc) { _svc = svc; }

        // Admin only
        [HttpGet]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Get([FromQuery] int lowStockThreshold = 10, [FromQuery] int topCount = 10)
        {
            var dto = await _svc.GetDashboardAsync(lowStockThreshold, topCount);
            return Ok(dto);
        }
    }
}
