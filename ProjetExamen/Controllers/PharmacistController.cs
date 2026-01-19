using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ProjetExamen.DTOs;
using ProjetExamen.Services;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;

namespace ProjetExamen.Controllers
{
    [ApiController]
    [Route("api/pharmacists")]
    [Authorize(Roles = "ADMIN")] // Only admin can manage pharmacists
    public class PharmacistController : ControllerBase
    {
        private readonly IPharmacistService _pharmacistService;

        public PharmacistController(IPharmacistService pharmacistService)
        {
            _pharmacistService = pharmacistService;
        }

        // GET: api/pharmacist?page=1&pageSize=10&search=amine
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
        {
            var result = await _pharmacistService.GetAllAsync(page, pageSize, search);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var pharmacist = await _pharmacistService.GetByIdAsync(id);
            if (pharmacist == null) return NotFound();
            return Ok(pharmacist);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PharmacistCreateDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    message = "Validation error",
                    errors = ModelState.Values.SelectMany(v => v.Errors)
                                              .Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var pharmacist = await _pharmacistService.CreateAsync(dto);

                if (pharmacist == null)
                {
                    return BadRequest(new { message = "Erreur lors de la création du pharmacien." });
                }

                return Ok(pharmacist);
            }
            catch (InvalidOperationException ex)
            {
                // Custom errors: email exists, identity errors, etc.
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                // Unexpected errors
                return StatusCode(500, new { message = "Une erreur interne est survenue." });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PharmacistUpdateDTO dto)
        {
            try
            {
                bool updated = await _pharmacistService.UpdateAsync(id, dto);

                if (!updated)
                    return BadRequest(new { message = "Update failed." });

                return Ok(new { message = "Pharmacist updated successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _pharmacistService.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }

}
