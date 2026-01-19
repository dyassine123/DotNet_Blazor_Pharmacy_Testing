namespace ProjetExamen.DTOs
{
    public class TopMedicationDto
    {
        public int MedicationId { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string NomGenerique { get; set; } = string.Empty;
        public int TotalPrescribed { get; set; }
    }

    public class DashboardDto
    {
        public int TotalMedications { get; set; }
        public int TotalPatients { get; set; }
        public int PrescriptionsToday { get; set; }
        public int PrescriptionsThisMonth { get; set; }
        public int LowStockCount { get; set; }
        public List<MedicationStockDTO> LowStock { get; set; } = new();
        public List<TopMedicationDto> TopMedications { get; set; } = new();
        public int AuditActionsLast7Days { get; set; }
        public List<KeyValuePair<string, int>> ActionsByTableLast7Days { get; set; } = new();
    }
}