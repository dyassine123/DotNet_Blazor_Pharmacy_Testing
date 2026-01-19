using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ProjetExamen.Models
{
    public class PrescriptionAudit
    {
        [Key]
        public int AuditId { get; set; }

        public int? PrescriptionId { get; set; }
        public Prescription Prescription { get; set; }

        public string Action { get; set; }

        public int? PharmacistId { get; set; } 
        public Pharmacist Pharmacist { get; set; }

        public DateTime DateAction { get; set; } = DateTime.UtcNow;
        public string ChampsModifies { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
