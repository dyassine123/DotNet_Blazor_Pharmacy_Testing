

namespace ProjetExamen.Services
{
    using ProjetExamen.DTOs;

    public interface IPrescriptionService
    {
        Task<IEnumerable<PrescriptionDTO>> GetAllAsync(int page, int pageSize, string? patientName = null);
        Task<PrescriptionDTO?> GetByIdAsync(int id);
        Task<PrescriptionDTO> CreateAsync(PrescriptionCreateDTO dto);
        Task<bool> UpdateAsync(int id, PrescriptionUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }

}
