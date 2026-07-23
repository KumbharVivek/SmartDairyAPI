using SmartDairy.DTO;
using SmartDairy.Interface;

namespace SmartDairy.Service
{
    public class ReportService : IReportService
    {
        private readonly IReportRepository _repository;

        public ReportService(IReportRepository repository)
        {
            _repository = repository;
        }

        // Daily Report
        public async Task<List<DailyReportDTO>> GetDailyReportAsync(DateTime date)
        {
            return await _repository.GetDailyReportAsync(date);
        }

        public Task<FarmerLedgerDTO?> GetFarmerLedgerAsync(int farmerId)
        {
            throw new NotImplementedException();
        }

        // Monthly Report
        public async Task<List<MonthlyReportDTO>> GetMonthlyReportAsync(int month, int year)
        {
            return await _repository.GetMonthlyReportAsync(month, year);
        }
    }
}