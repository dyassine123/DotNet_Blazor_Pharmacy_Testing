using ProjetExamen.DTOs;
using ProjetExamen.Models;

namespace ProjetExamen.Services
{
    using ProjetExamen.DTOs;

    public interface IMedicationService
    {
        Task<IEnumerable<MedicationDTO>> GetAllAsync(int page, int pageSize, string? search);
        Task<MedicationDTO?> GetByIdAsync(int id);
        Task<MedicationDTO> CreateAsync(MedicationCreateDTO dto);
        Task<bool> UpdateAsync(int id, MedicationUpdateDTO dto);
        Task<bool> DeleteAsync(int id);

        // Stock management
        Task<int?> GetStockAsync(int medicationId);
        Task<bool> AddStockAsync(int medicationId, UpdateStockDTO dto);
        Task<bool> RemoveStockAsync(int medicationId, UpdateStockDTO dto);
        Task<IEnumerable<MedicationStockDTO>> GetLowStockAsync(int threshold);
        Task<IEnumerable<MedicationDTO>> GetExpiringMedicationsAsync(int daysThreshold);
        Task<IEnumerable<StockTransaction>> GetStockTransactionHistoryAsync(int medicationId);
    }

}
