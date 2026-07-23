namespace SmartDairy.DTO
{
    public class MonthlyReportDTO
    {
        public string FarmerCode { get; set; } = string.Empty;

        public string FarmerName { get; set; } = string.Empty;

        public decimal TotalLiters { get; set; }

        public decimal TotalAmount { get; set; }
    }
}