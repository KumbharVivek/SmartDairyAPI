using SmartDairy.DTO;
using SmartDairy.Interface;

namespace SmartDairy.Service
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _repository;

        public DashboardService(IDashboardRepository repository)
        {
            _repository = repository;
        }

        public async Task<DashboardDTO> GetDashboardAsync()
        {
            return await _repository.GetDashboardAsync();
        }
    }
}