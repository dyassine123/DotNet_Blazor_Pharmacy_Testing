using ProjetExamen.DTOs;

namespace ProjetExamen.Services
{
    using ProjetExamen.DTOs;

    public interface IPatientService
    {
        Task<IEnumerable<PatientDTO>> GetAllAsync(int page, int pageSize, string? search);
        Task<PatientDTO?> GetByIdAsync(int id);
        Task<PatientDTO> CreateAsync(PatientCreateDTO dto);
        Task<bool> UpdateAsync(int id, PatientUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }


}
