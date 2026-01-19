using Microsoft.AspNetCore.Mvc;
using ProjetExamen.DTOs;
using ProjetExamen.Services;

namespace ProjetExamen.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        //[HttpPost("register")]
        //public async Task<IActionResult> Register(RegisterPharmacistDTO dto)
        //{
        //    try
        //    {
        //        var res = await _auth.RegisterAsync(dto);
        //        return Ok(res);
        //    }
        //    catch (InvalidOperationException ex)
        //    {
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            var res = await _auth.LoginAsync(dto);
            if (res == null) return Unauthorized(new { message = "Email ou mot de passe invalide" });
            return Ok(res);
        }
    }
}
