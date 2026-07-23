using SmartDairy.DTO;

namespace SmartDairy.Interface
{
    public interface IReportService
    {
        Task<List<DailyReportDTO>> GetDailyReportAsync(DateTime date);

        Task<List<MonthlyReportDTO>> GetMonthlyReportAsync(int month, int year);
        Task<FarmerLedgerDTO?> GetFarmerLedgerAsync(int farmerId);
    }
}