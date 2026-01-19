
namespace ProjetExamen.Services
{

    using ProjetExamen.DTOs;

    public interface IPharmacistService
    {
        Task<IEnumerable<PharmacistDTO>> GetAllAsync(int page, int pageSize, string? search);
        Task<PharmacistDTO?> GetByIdAsync(int id);
        Task<PharmacistDTO> CreateAsync(PharmacistCreateDTO dto);
        Task<bool> UpdateAsync(int id, PharmacistUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }

}
