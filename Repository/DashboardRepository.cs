using Microsoft.EntityFrameworkCore;
using SmartDairy.Context;
using SmartDairy.DTO;
using SmartDairy.Interface;

namespace SmartDairy.Repository
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly SmartContext _context;

        public DashboardRepository(SmartContext context)
        {
            _context = context;
        }

        public async Task<DashboardDTO> GetDashboardAsync()
        {
            return new DashboardDTO
            {
                TotalFarmers = await _context.Farmers.CountAsync(),

                ActiveFarmers = await _context.Farmers
                    .CountAsync(f => f.IsActive),

                TodayMilkCollection = await _context.MilkCollections
                    .Where(m => m.CollectionDate.Date == DateTime.Today)
                    .SumAsync(m => (decimal?)m.Liters) ?? 0,

                TotalMilkCollection = await _context.MilkCollections
                    .SumAsync(m => (decimal?)m.Liters) ?? 0,

                TotalPayments = await _context.Payments
                    .SumAsync(p => (decimal?)p.TotalAmount) ?? 0
            };
        }
    }
}