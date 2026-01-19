using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjetExamen.DTOs;
using ProjetExamen.Services;

namespace ProjetExamen.Controllers
{
    [ApiController]
    [Route("api/medications")]
    [Authorize(Roles = "ADMIN,PHARMACIST")]
    public class MedicationController : ControllerBase
    {
        private readonly IMedicationService _medicationService;

        public MedicationController(IMedicationService medicationService)
        {
            _medicationService = medicationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
        {
            try
            {
                var meds = await _medicationService.GetAllAsync(page, pageSize, search);
                return Ok(meds);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching medications.", details = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var med = await _medicationService.GetByIdAsync(id);
                if (med == null) return NotFound();
                return Ok(med);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching the medication.", details = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MedicationCreateDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new { message = "Validation error", errors = ModelState });

                var med = await _medicationService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = med.MedicationId }, med);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the medication.", details = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] MedicationUpdateDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new { message = "Validation error", errors = ModelState });

                var updated = await _medicationService.UpdateAsync(id, dto);
                if (!updated) return NotFound();
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating the medication.", details = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _medicationService.DeleteAsync(id);
                if (!deleted) return NotFound();
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the medication.", details = ex.Message });
            }
        }

        [HttpGet("{id}/stock")]
        public async Task<IActionResult> GetStock(int id)
        {
            try
            {
                var stock = await _medicationService.GetStockAsync(id);
                if (stock == null) return NotFound();
                return Ok(stock);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching stock.", details = ex.Message });
            }
        }

        [HttpPost("{id}/add-stock")]
        public async Task<IActionResult> AddStock(int id, [FromBody] UpdateStockDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new { message = "Validation error", errors = ModelState });

                var ok = await _medicationService.AddStockAsync(id, dto);
                return ok ? Ok("Stock added successfully.") : NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while adding stock.", details = ex.Message });
            }
        }

        [HttpPost("{id}/remove-stock")]
        public async Task<IActionResult> RemoveStock(int id, [FromBody] UpdateStockDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new { message = "Validation error", errors = ModelState });

                var ok = await _medicationService.RemoveStockAsync(id, dto);
                if (!ok) return BadRequest("Not enough stock or invalid medication.");
                return Ok("Stock removed successfully.");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while removing stock.", details = ex.Message });
            }
        }

        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStock([FromQuery] int threshold = 5)
        {
            try
            {
                var result = await _medicationService.GetLowStockAsync(threshold);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching low stock medications.", details = ex.Message });
            }
        }
        [HttpGet("expiring")]
        public async Task<IActionResult> GetExpiring([FromQuery] int days = 7)
        {
            try
            {
                var result = await _medicationService.GetExpiringMedicationsAsync(days);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching expiring medications.", details = ex.Message });
            }
        }

        [HttpGet("{id}/history")]
        public async Task<IActionResult> GetHistory(int id)
        {
            try
            {
                var result = await _medicationService.GetStockTransactionHistoryAsync(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching history.", details = ex.Message });
            }
        }
    }
}