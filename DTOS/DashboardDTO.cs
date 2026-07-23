namespace SmartDairy.DTO
{
    public class DashboardDTO
    {
        public int TotalFarmers { get; set; }
        public int ActiveFarmers { get; set; }
        public decimal TodayMilkCollection { get; set; }
        public decimal TotalMilkCollection { get; set; }
        public decimal TotalPayments { get; set; }
    }
}