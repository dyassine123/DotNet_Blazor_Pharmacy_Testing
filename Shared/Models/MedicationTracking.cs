namespace ProjetExamen.Models
{
    public class MedicationTracking
    {
        public int MedicationTrackingId { get; set; }

        public int PatientId { get; set; }
        public Patient Patient { get; set; }

        public int MedicationId { get; set; }
        public Medication Medication { get; set; }

        public DateTime DateDebut { get; set; }
        public DateTime? DateFin { get; set; }
        public string Statut { get; set; } = string.Empty;
        public string Remarques { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;

    }

}
