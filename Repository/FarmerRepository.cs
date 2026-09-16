 using Microsoft.EntityFrameworkCore;
using SmartDairy.Context;
using SmartDairy.Entities;
using SmartDairy.Interface;

namespace SmartDairy.Repository
{
    public class FarmerRepository : IFarmerRepository
    {
        private readonly SmartContext _context;

        public FarmerRepository(SmartContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Farmer farmer)
        {
            _context.Farmers.Add(farmer);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var farmer = await _context.Farmers.FindAsync(id);

            if (farmer != null)
            {
                _context.Farmers.Remove(farmer);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<List<Farmer>> GetAllAsync()
        {
            return await _context.Farmers.ToListAsync();
        }

        public async Task<Farmer?> GetByIdAsync(int id)
        {
            return await _context.Farmers
         .AsNoTracking()
         .FirstOrDefaultAsync(x => x.FarmerId == id);
        }

        public async Task UpdateAsync(Farmer farmer)
        {
            var data = await _context.Farmers.FindAsync(farmer.FarmerId);

            if (data == null)
                return;

            data.FarmerCode = farmer.FarmerCode;
            data.FarmerName = farmer.FarmerName;
            data.Mobile = farmer.Mobile;
            data.Village = farmer.Village;
            data.Address = farmer.Address;
            data.IsActive = farmer.IsActive;

            await _context.SaveChangesAsync();
        }
    }
}
