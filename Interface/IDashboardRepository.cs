using SmartDairy.DTO;

namespace SmartDairy.Interface
{
    public interface IDashboardRepository
    {
        Task<DashboardDTO> GetDashboardAsync();
    }
}