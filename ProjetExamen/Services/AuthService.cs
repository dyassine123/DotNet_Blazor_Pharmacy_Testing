using Audit.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ProjetExamen.Data;
using ProjetExamen.DTOs;
using ProjetExamen.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ProjetExamen.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _db;
        private readonly IConfiguration _config;

        public AuthService(UserManager<IdentityUser> userManager,
                           ApplicationDbContext db,
                           IConfiguration config)
        {
            _userManager = userManager;
            _db = db;
            _config = config;
        }

        public async Task<AuthResponseDTO> RegisterAsync(RegisterPharmacistDTO dto)
        {
            // 1) create Identity user
            var existing = await _userManager.FindByEmailAsync(dto.Email);
            if (existing != null)
                throw new InvalidOperationException("Email déjà utilisé.");

            var user = new IdentityUser { UserName = dto.Email, Email = dto.Email, EmailConfirmed = true };
            var createResult = await _userManager.CreateAsync(user, dto.Password);
            if (!createResult.Succeeded)
            {
                var msg = string.Join("; ", createResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException("Impossible de créer l'utilisateur: " + msg);
            }

            // 2) assign role (ensure roles seeded elsewhere)
            if (!await _userManager.IsInRoleAsync(user, "Pharmacist"))
                await _userManager.AddToRoleAsync(user, "Pharmacist");

            // 3) create Pharmacist entity linked to user
            var pharmacist = new Pharmacist
            {
                UserId = user.Id,
                Nom = dto.Nom,
                Prenom = dto.Prenom,
                Telephone = dto.Telephone,
                DateInscription = DateTime.UtcNow
            };

            _db.Pharmacists.Add(pharmacist);
            await _db.SaveChangesAsync();

            // 4) generate token
            var roles = await _userManager.GetRolesAsync(user);
            return await GenerateAuthResponse(user, pharmacist.PharmacistId, roles);
        }

        public async Task<AuthResponseDTO> LoginAsync(LoginDTO dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null) return null;

            var valid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!valid) return null;

            // find pharmacist row if exists
            var pharmacist = await _db.Pharmacists.FirstOrDefaultAsync(p => p.UserId == user.Id);
            var roles = await _userManager.GetRolesAsync(user);

            // audit part
            if (pharmacist != null)
            {
                await _userManager.AddClaimAsync(user, new Claim("PharmacistId", pharmacist.PharmacistId.ToString()));
                await _userManager.AddClaimAsync(user, new Claim("PharmacistName", $"{pharmacist.Prenom} {pharmacist.Nom}"));
            }

            return await GenerateAuthResponse(user, pharmacist?.PharmacistId, roles);
        }

        private async Task<AuthResponseDTO> GenerateAuthResponse(IdentityUser user, int? pharmacistId, IList<string> roles)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
                new Claim("pharmacistId", pharmacistId?.ToString() ?? "")
            };

            // add role claims
            foreach (var r in roles)
                claims.Add(new Claim(ClaimTypes.Role, r));

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(double.TryParse(_config["Jwt:ExpiryHours"], out var h) ? h : 6),
                signingCredentials: creds
            );

            return new AuthResponseDTO
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                UserId = user.Id,
                PharmacistId = pharmacistId,
                Email = user.Email,
                Roles = roles
            };
        }
    }
}
