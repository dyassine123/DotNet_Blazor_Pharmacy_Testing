namespace ProjetExamen.Models
{
    public class Medication
    {
        public int MedicationId { get; set; }
        public string Nom { get; set; }
        public string NomGenerique { get; set; }
        public string Fabricant { get; set; }
        public DateTime DateExpiration { get; set; }
        public int Stock { get; set; } = 0;
        public string Forme { get; set; }
        public string Dosage { get; set; }
        public string UnitéDosage { get; set; }
        public string Description { get; set; }
        public string ClasseTherapeutique { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;


        public ICollection<PrescriptionDetail> PrescriptionDetails { get; set; }
        public ICollection<MedicationTracking> Tracking { get; set; }
        public List<StockTransaction> StockTransactions { get; set; }

    }

}
