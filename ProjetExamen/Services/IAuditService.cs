using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using ProjetExamen.Models;

namespace ProjetExamen.Services
{
    public interface IAuditService
    {
        Task LogAsync(string table, string action, object entity);
        Task LogUpdateAsync(string table, object entity, PropertyValues originalValues, DbContext context);
        Task LogPrescriptionUpdateAsync(Prescription oldPres, Prescription pres, int pharmacistId);
    }
}
