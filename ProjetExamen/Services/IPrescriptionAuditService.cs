

using ProjetExamen.DTOs;

namespace ProjetExamen.Services
{
    public interface IPrescriptionAuditService
    {
        Task<IEnumerable<PrescriptionAuditDTO>> GetByPrescriptionAsync(int prescriptionId);
        Task AddAsync(PrescriptionAuditCreateDTO dto);
    }
}