using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjetExamen.DTOs;
using ProjetExamen.Services;

namespace ProjetExamen.Controllers
{
    [ApiController]
    [Route("api/prescription-audits")]
    [Authorize(Roles = "PHARMACIST,ADMIN")]
    public class PrescriptionAuditController : ControllerBase
    {
        private readonly IPrescriptionAuditService _audit;

        public PrescriptionAuditController(IPrescriptionAuditService audit)
        {
            _audit = audit;
        }

        [HttpGet("by-prescription/{prescriptionId}")]
        public async Task<IActionResult> GetByPrescription(int prescriptionId)
        {
            var list = await _audit.GetByPrescriptionAsync(prescriptionId);
            return Ok(list);
        }

        // optional endpoint to add audit manually (normally services add audits internally)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PrescriptionAuditCreateDTO dto)
        {
            await _audit.AddAsync(dto);
            return Ok();
        }
    }
}
