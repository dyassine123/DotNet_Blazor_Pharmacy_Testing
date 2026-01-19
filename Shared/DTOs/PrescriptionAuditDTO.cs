
  namespace ProjetExamen.DTOs
{
    public class PrescriptionAuditDTO
    {
        public int AuditId { get; set; }
        public int PrescriptionId { get; set; }
        public string Action { get; set; } = string.Empty;
        public int PharmacistId { get; set; }
        public string ChampsModifies { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class PrescriptionAuditCreateDTO
    {
        public int PrescriptionId { get; set; }
        public string Action { get; set; } = string.Empty;
        public int PharmacistId { get; set; }
        public string ChampsModifies { get; set; } = string.Empty;
    }
}

