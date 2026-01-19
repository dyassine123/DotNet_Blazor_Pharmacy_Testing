namespace ProjetExamen.Models
{
    public class AuditLog
    {
        public int Id { get; set; }

        public string TableName { get; set; } = null!;
        public string Action { get; set; } = null!;
        public string AuditData { get; set; } = null!;
        public int? PharmacistId { get; set; }
        public string? PharmacistName { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
