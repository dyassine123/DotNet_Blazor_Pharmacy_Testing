
namespace ProjetExamen.Services
{

    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
    using ProjetExamen.Data;
    using ProjetExamen.DTOs;
    using ProjetExamen.Models;

    public class PharmacistService : IPharmacistService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public PharmacistService(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Get all pharmacists with paging and optional search
        public async Task<IEnumerable<PharmacistDTO>> GetAllAsync(int page, int pageSize, string? search)
        {
            var query = _context.Pharmacists.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(p =>
                    p.Nom.Contains(search) ||
                    p.Prenom.Contains(search));

            var pharmacists = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var result = new List<PharmacistDTO>();
            foreach (var p in pharmacists)
            {
                var user = await _userManager.FindByIdAsync(p.UserId);
                result.Add(new PharmacistDTO
                {
                    PharmacistId = p.PharmacistId,
                    UserId = p.UserId,
                    Email = user?.Email,
                    Nom = p.Nom,
                    Prenom = p.Prenom,
                    Telephone = p.Telephone,
                    DateInscription = p.DateInscription
                });
            }

            return result;
        }


        // Get by PharmacistId
        public async Task<PharmacistDTO?> GetByIdAsync(int id)
        {
            var pharmacist = await _context.Pharmacists.FindAsync(id);
            if (pharmacist == null) return null;

            var user = await _userManager.FindByIdAsync(pharmacist.UserId);

            return new PharmacistDTO
            {
                PharmacistId = pharmacist.PharmacistId,
                UserId = pharmacist.UserId,
                Email = user?.Email, // <-- only from IdentityUser
                Nom = pharmacist.Nom,
                Prenom = pharmacist.Prenom,
                Telephone = pharmacist.Telephone,
                DateInscription = pharmacist.DateInscription
            };
        }

        // Create a new pharmacist (IdentityUser + Pharmacist table)
        public async Task<PharmacistDTO> CreateAsync(PharmacistCreateDTO dto)
        {
            // 1) Check if user with same email exists
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
            {
                throw new InvalidOperationException("L'email existe déjà.");
            }

            // 2) Create IdentityUser
            var user = new IdentityUser
            {
                UserName = dto.Email,
                Email = dto.Email
            };

            var identityResult = await _userManager.CreateAsync(user, dto.Password);

            if (!identityResult.Succeeded)
            {
                var errors = identityResult.Errors
                    .Select(e => e.Description)
                    .ToList();

                throw new InvalidOperationException(
                    string.Join(" | ", errors)
                );
            }

            // 3) Assign Pharmacist role
            await _userManager.AddToRoleAsync(user, "PHARMACIST");

            // 4) Create Pharmacist in DB
            var pharmacist = new Pharmacist
            {
                UserId = user.Id,
                Nom = dto.Nom,
                Prenom = dto.Prenom,
                Telephone = dto.Telephone,
                DateInscription = DateTime.UtcNow
            };

            _context.Pharmacists.Add(pharmacist);
            await _context.SaveChangesAsync();

            // 5) Return final DTO
            return new PharmacistDTO
            {
                PharmacistId = pharmacist.PharmacistId,
                UserId = user.Id,
                Email = user.Email,
                Nom = pharmacist.Nom,
                Prenom = pharmacist.Prenom,
                Telephone = pharmacist.Telephone,
                DateInscription = pharmacist.DateInscription
            };
        }


        // Update pharmacist info (not password)
        public async Task<bool> UpdateAsync(int id, PharmacistUpdateDTO dto)
        {
            var pharmacist = await _context.Pharmacists.FindAsync(id);
            if (pharmacist == null)
                throw new Exception("Pharmacist not found.");

            var user = await _userManager.FindByIdAsync(pharmacist.UserId);
            if (user == null)
                throw new Exception("Identity user not found.");

            // Check if new email already exists for another user
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null && existingUser.Id != user.Id)
                throw new Exception("This email is already in use.");

            // Update Identity
            user.Email = dto.Email;
            user.UserName = dto.Email;

            var identityResult = await _userManager.UpdateAsync(user);

            if (!identityResult.Succeeded)
                throw new Exception(identityResult.Errors.First().Description);

            // Update Pharmacist info
            pharmacist.Nom = dto.Nom;
            pharmacist.Prenom = dto.Prenom;
            pharmacist.Telephone = dto.Telephone;

            await _context.SaveChangesAsync();
            return true;
        }


        // Delete pharmacist (both IdentityUser + Pharmacist table)
        public async Task<bool> DeleteAsync(int id)
        {
            var pharmacist = await _context.Pharmacists.FindAsync(id);
            if (pharmacist == null) return false;

            var user = await _userManager.FindByIdAsync(pharmacist.UserId);
            if (user != null)
                await _userManager.DeleteAsync(user);

            _context.Pharmacists.Remove(pharmacist);
            await _context.SaveChangesAsync();
            return true;
        }


    }



}
