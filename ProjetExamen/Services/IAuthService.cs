using ProjetExamen.DTOs;

namespace ProjetExamen.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDTO> RegisterAsync(RegisterPharmacistDTO dto);
        Task<AuthResponseDTO> LoginAsync(LoginDTO dto);
    }
}
