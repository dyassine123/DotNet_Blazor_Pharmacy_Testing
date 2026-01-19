namespace ProjetExamen.Models
{
    public class Prescription
    {
        public int PrescriptionId { get; set; }

        public int PatientId { get; set; }
        public Patient Patient { get; set; }

        public int PharmacistId { get; set; }
        public Pharmacist Pharmacist { get; set; }

        public DateTime DatePrescription { get; set; }
        public DateTime DateExpiration { get; set; }
        public string Statut { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;


        public ICollection<PrescriptionDetail> Details { get; set; }
        public ICollection<PrescriptionAudit> Audits { get; set; }
    }

}
