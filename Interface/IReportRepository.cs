using SmartDairy.DTO;

namespace SmartDairy.Interface
{
    public interface IReportRepository
    {
        // Daily Report
        Task<List<DailyReportDTO>> GetDailyReportAsync(DateTime date);

        // Monthly Report
        Task<List<MonthlyReportDTO>> GetMonthlyReportAsync(int month, int year);
        Task<FarmerLedgerDTO?> GetFarmerLedgerAsync(int farmerId);
    }
}