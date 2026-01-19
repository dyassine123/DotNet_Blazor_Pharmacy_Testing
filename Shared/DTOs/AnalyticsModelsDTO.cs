namespace ProjetExamen.DTOs
{
    public class MedicationStat
    {
        public string Name { get; set; }
        public int Count { get; set; }
    }

    public class DailyVisit
    {
        public DateTime Date { get; set; }
        public int Visits { get; set; }
    }

    public class StockUsage
    {
        public DateTime Date { get; set; }
        public int QuantityUsed { get; set; }
    }

    public class ExpireItem
    {
        public string Medication { get; set; }
        public int DaysLeft { get; set; }
    }

    public class PharmacyAnalyticsDto
    {
        public List<MedicationStat> TopMedications { get; set; }
        public List<DailyVisit> DailyVisits { get; set; }
        public List<StockUsage> StockTrend { get; set; }
        public List<ExpireItem> ExpiringMedications { get; set; }
    }

}