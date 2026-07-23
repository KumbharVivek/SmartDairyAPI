namespace SmartDairy.DTO
{
    public class DailyReportDTO
    {
        public string FarmerCode { get; set; } = string.Empty;

        public string FarmerName { get; set; } = string.Empty;

        public DateTime CollectionDate { get; set; }

        public string Shift { get; set; } = string.Empty;

        public string AnimalType { get; set; } = string.Empty;

        public decimal Liters { get; set; }

        public decimal Fat { get; set; }

        public decimal SNF { get; set; }

        public decimal Rate { get; set; }

        public decimal Amount { get; set; }
    }
}