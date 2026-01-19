using System.ComponentModel.DataAnnotations;

namespace ProjetExamen.DTOs
{
    public class PrescriptionDTO
    {
        public int PrescriptionId { get; set; }
        public int PatientId { get; set; }
        public int PharmacistId { get; set; }
        public DateTime DatePrescription { get; set; }
        public DateTime DateExpiration { get; set; }
        public string Statut { get; set; } = string.Empty;

        // Details list
        public List<PrescriptionDetailDTO> Details { get; set; } = new List<PrescriptionDetailDTO>();
    }

    public class PrescriptionDetailDTO
    {
        public int MedicationId { get; set; }
        public int Quantite { get; set; }
        public string Posologie { get; set; } = string.Empty;
        public int Frequence { get; set; }
        public int Duree { get; set; }
    }

    public class PrescriptionCreateDTO
    {
        [Required(ErrorMessage = "Patient is required")]
        public int? PatientId { get; set; }

        [Required(ErrorMessage = "Pharmacist is required")]
        public int? PharmacistId { get; set; }
        public DateTime DateExpiration { get; set; }
        public string Statut { get; set; } = "Active";

        // Include the list of medication details
        public List<PrescriptionDetailCreateDTO> Details { get; set; } = new List<PrescriptionDetailCreateDTO>();
    }

    public class PrescriptionDetailCreateDTO
    {
        public int MedicationId { get; set; }
        public int Quantite { get; set; }
        public string Posologie { get; set; } = string.Empty;
        public int Frequence { get; set; }
        public int Duree { get; set; }
    }

    public class PrescriptionUpdateDTO
    {
        [Required(ErrorMessage = "Patient is required")]
        public int? PatientId { get; set; }

        [Required(ErrorMessage = "Pharmacist is required")]
        public int? PharmacistId { get; set; }
        public DateTime? DateExpiration { get; set; }
        public string? Statut { get; set; }

        // Full details update (not just IDs)
        public List<PrescriptionDetailCreateDTO>? Details { get; set; }
    }

}
