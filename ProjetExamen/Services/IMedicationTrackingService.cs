using ProjetExamen.DTOs;

namespace ProjetExamen.Services
{
    public interface IMedicationTrackingService
    {
        Task<IEnumerable<MedicationTrackingDTO>> GetAllAsync(int page = 1, int pageSize = 20, int? patientId = null, int? medicationId = null);
        Task<MedicationTrackingDTO?> GetByIdAsync(int id);
        Task<MedicationTrackingDTO> CreateAsync(MedicationTrackingCreateDTO dto);
        Task<bool> UpdateAsync(int id, MedicationTrackingUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}