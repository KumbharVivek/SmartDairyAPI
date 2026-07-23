using SmartDairy.DTO;

namespace SmartDairy.Interface
{
    public interface IDashboardService
    {
        Task<DashboardDTO> GetDashboardAsync();
    }
}