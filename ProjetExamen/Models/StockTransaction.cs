namespace ProjetExamen.Models
{
    public class StockTransaction
    {
        public int StockTransactionId { get; set; }
        public int MedicationId { get; set; }
        public Medication Medication { get; set; }

        public int QuantityChanged { get; set; }   // +10 = added, -5 = removed, -3
        public string Type { get; set; }           // "ADD", "REMOVE"
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;

    }
}
