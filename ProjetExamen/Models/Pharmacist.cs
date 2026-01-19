namespace ProjetExamen.Models
{
    public class Pharmacist
    {
        public int PharmacistId { get; set; }
        public string UserId { get; set; } // link to IdentityUser
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Telephone { get; set; }
        public DateTime DateInscription { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;


        public ICollection<Prescription> Prescriptions { get; set; }
    }
}
