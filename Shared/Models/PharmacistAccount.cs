using System.ComponentModel.DataAnnotations;

namespace ProjetExamen.Models
{
    public class PharmacistAccount
    {
        [Key]
        public int AccountId { get; set; }
        public int PharmacistId { get; set; }
        public DateTime DerniereConnexion { get; set; }
        public bool IsActive { get; set; }
        public int NombreEssaisConnexion { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;


        public Pharmacist Pharmacist { get; set; }
    }

}
