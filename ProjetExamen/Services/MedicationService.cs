using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using ProjetExamen.Data;
using ProjetExamen.DTOs;
using ProjetExamen.Models;

namespace ProjetExamen.Services
{
    public class MedicationService : IMedicationService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IAuditService _audit;

        public MedicationService(ApplicationDbContext context, IMapper mapper, IAuditService audit)
        {
            _context = context;
            _mapper = mapper;
            _audit = audit;
        }

        // ------------------------------------------------------------
        // GET ALL (with pagination & search)
        // ------------------------------------------------------------
        public async Task<IEnumerable<MedicationDTO>> GetAllAsync(int page, int pageSize, string? search)
        {
            var query = _context.Medications.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(m => m.Nom.Contains(search));

            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<MedicationDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<MedicationDTO?> GetByIdAsync(int id)
        {
            var med = await _context.Medications.FindAsync(id);
            return med == null ? null : _mapper.Map<MedicationDTO>(med);
        }

        // ------------------------------------------------------------
        // CREATE
        // ------------------------------------------------------------
        public async Task<MedicationDTO> CreateAsync(MedicationCreateDTO dto)
        {
            var med = _mapper.Map<Medication>(dto);
            _context.Medications.Add(med);
            await _context.SaveChangesAsync();

            // Audit
            await _audit.LogAsync("Medications", "Create", med);

            return _mapper.Map<MedicationDTO>(med);
        }

        // ------------------------------------------------------------
        // UPDATE
        // ------------------------------------------------------------
        public async Task<bool> UpdateAsync(int id, MedicationUpdateDTO dto)
        {
            var med = await _context.Medications.FindAsync(id);
            if (med == null) return false;

            // Clone original values BEFORE mapping
            var entry = _context.Entry(med);
            var originalValues = entry.OriginalValues.Clone();

            // Apply changes
            _mapper.Map(dto, med);

            await _context.SaveChangesAsync();

            // Audit update
            await _audit.LogUpdateAsync("Medications", med, originalValues, _context);

            return true;
        }

        // ------------------------------------------------------------
        // DELETE
        // ------------------------------------------------------------
        public async Task<bool> DeleteAsync(int id)
        {
            var med = await _context.Medications.FindAsync(id);
            if (med == null) return false;

            _context.Medications.Remove(med);
            await _context.SaveChangesAsync();

            // Audit delete
            await _audit.LogAsync("Medications", "Delete", med);

            return true;
        }

        // ------------------------------------------------------------
        // STOCK TRANSACTIONS
        // ------------------------------------------------------------
        private async Task AddTransactionAsync(int medicationId, int quantity, string type, string? notes)
        {
            var tx = new StockTransaction
            {
                MedicationId = medicationId,
                QuantityChanged = quantity,
                Type = type,
                Notes = notes
            };

            _context.StockTransactions.Add(tx);
            await _context.SaveChangesAsync();
        }

        public async Task<int?> GetStockAsync(int medicationId)
        {
            var med = await _context.Medications.FindAsync(medicationId);
            return med?.Stock;
        }

        public async Task<bool> AddStockAsync(int medicationId, UpdateStockDTO dto)
        {
            if (dto.Quantity <= 0) 
                throw new InvalidOperationException("La quantité doit être supérieure à zéro.");

            var med = await _context.Medications.FindAsync(medicationId);
            if (med == null) return false;

            // Clone original values before change
            var entry = _context.Entry(med);
            var originalValues = entry.OriginalValues.Clone();

            med.Stock += dto.Quantity;
            await AddTransactionAsync(medicationId, dto.Quantity, "ADD", dto.Notes);
            await _context.SaveChangesAsync();

            await _audit.LogUpdateAsync("Medications", med, originalValues, _context);

            return true;
        }

        public async Task<bool> RemoveStockAsync(int medicationId, UpdateStockDTO dto)
        {
            if (dto.Quantity <= 0) 
                throw new InvalidOperationException("La quantité doit être supérieure à zéro.");

            var med = await _context.Medications.FindAsync(medicationId);
            if (med == null) return false;

            if (dto.Quantity > med.Stock)
                throw new InvalidOperationException("Stock insuffisant.");

            // Clone original values before change
            var entry = _context.Entry(med);
            var originalValues = entry.OriginalValues.Clone();

            med.Stock -= dto.Quantity;
            await AddTransactionAsync(medicationId, -dto.Quantity, "REMOVE", dto.Notes);
            await _context.SaveChangesAsync();

            await _audit.LogUpdateAsync("Medications", med, originalValues, _context);

            return true;
        }

        public async Task<IEnumerable<MedicationStockDTO>> GetLowStockAsync(int threshold)
        {
            return await _context.Medications
                .Where(m => m.Stock <= threshold)
                .Select(m => new MedicationStockDTO
                {
                    MedicationId = m.MedicationId,
                    Nom = m.Nom,
                    Stock = m.Stock
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<MedicationDTO>> GetExpiringMedicationsAsync(int daysThreshold)
        {
            var limitDate = DateTime.UtcNow.AddDays(daysThreshold);
            // Assuming DateExpiration is a property on Medication
            var expiring = await _context.Medications
                .Where(m => m.DateExpiration <= limitDate && m.DateExpiration >= DateTime.UtcNow) // optional: filter out already expired? Or include them? Let's include future expirations + expired? Usually "Expiring Soon" means future. 
                // Let's just say <= limitDate. If it's already expired, it's definitely "issue".
                .Where(m => m.DateExpiration <= limitDate)
                .OrderBy(m => m.DateExpiration)
                .ProjectTo<MedicationDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return expiring;
        }

        public async Task<IEnumerable<StockTransaction>> GetStockTransactionHistoryAsync(int medicationId)
        {
            return await _context.StockTransactions
                .Where(t => t.MedicationId == medicationId)
                .OrderByDescending(t => t.Date) // Assuming there is a created date, check Entity
                .ToListAsync();
        }
    }
}