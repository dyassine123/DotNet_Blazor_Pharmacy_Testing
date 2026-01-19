namespace ProjetExamen.Services
{
    using AutoMapper;
    using AutoMapper.QueryableExtensions;
    using Microsoft.EntityFrameworkCore;
    using ProjetExamen.Data;
    using ProjetExamen.DTOs;
    using ProjetExamen.Models;

    public class PatientService : IPatientService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IAuditService _audit;

        public PatientService(ApplicationDbContext context, IMapper mapper, IAuditService audit)
        {
            _context = context;
            _mapper = mapper;
            _audit = audit;
        }

        public async Task<IEnumerable<PatientDTO>> GetAllAsync(int page, int pageSize, string? search)
        {
            var query = _context.Patients.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p =>
                    p.Nom.Contains(search) ||
                    p.Prenom.Contains(search));
            }

            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<PatientDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<PatientDTO?> GetByIdAsync(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            return patient == null ? null : _mapper.Map<PatientDTO>(patient);
        }

        public async Task<PatientDTO> CreateAsync(PatientCreateDTO dto)
        {
            // Fix ANOM-06: Phone Regex Validation
            if (!System.Text.RegularExpressions.Regex.IsMatch(dto.Telephone, @"^\d{10}$"))
                throw new InvalidOperationException("Le numéro de téléphone doit contenir exactement 10 chiffres.");

            // Fix ANOM-03: Case Insensitive Email Check
            bool emailExists = await _context.Patients
                .AnyAsync(p => p.Email.ToLower() == dto.Email.ToLower());

            if (emailExists)
                throw new InvalidOperationException("L'email existe déjà.");

            // Check phone duplication
            bool phoneExists = await _context.Patients
                .AnyAsync(p => p.Telephone == dto.Telephone);

            if (phoneExists)
                throw new InvalidOperationException("Le numéro de téléphone existe déjà.");

            var patient = _mapper.Map<Patient>(dto);

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            await _audit.LogAsync("Patients", "Create", patient);

            return _mapper.Map<PatientDTO>(patient);
        }

        public async Task<bool> UpdateAsync(int id, PatientUpdateDTO dto)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return false;

            // Check unique constraints
            bool emailExists = await _context.Patients
                .AnyAsync(p => p.Email == dto.Email && p.PatientId != id);

            if (emailExists)
                throw new InvalidOperationException("L'email existe déjà pour un autre patient.");

            bool phoneExists = await _context.Patients
                .AnyAsync(p => p.Telephone == dto.Telephone && p.PatientId != id);

            if (phoneExists)
                throw new InvalidOperationException("Le numéro de téléphone existe déjà pour un autre patient.");

            var entry = _context.Entry(patient);
            var originalValues = entry.OriginalValues.Clone();

            _mapper.Map(dto, patient);

            await _context.SaveChangesAsync();

            await _audit.LogUpdateAsync("Patients", patient, originalValues, _context);

            return true;
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return false;

            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();

            await _audit.LogAsync("Patients", "Delete", patient);

            return true;
        }
    }
}
