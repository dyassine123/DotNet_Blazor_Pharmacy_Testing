
    namespace ProjetExamen.DTOs
    {
        public class MedicationTrackingDTO
        {
            public int MedicationTrackingId { get; set; }
            public int PatientId { get; set; }
            public int MedicationId { get; set; }
            public DateTime DateDebut { get; set; }
            public DateTime? DateFin { get; set; }
            public string Statut { get; set; } = string.Empty;
            public string Remarques { get; set; } = string.Empty;
            public DateTime CreatedAt { get; set; }
            public DateTime? UpdatedAt { get; set; }
        }

        public class MedicationTrackingCreateDTO
        {
            public int PatientId { get; set; }
            public int MedicationId { get; set; }
            public DateTime DateDebut { get; set; } = DateTime.UtcNow;
            public DateTime? DateFin { get; set; }
            public string Statut { get; set; } = string.Empty;
            public string Remarques { get; set; } = string.Empty;
        }

        public class MedicationTrackingUpdateDTO
        {
            public DateTime? DateFin { get; set; }
            public string? Statut { get; set; }
            public string? Remarques { get; set; }
        }
    }
