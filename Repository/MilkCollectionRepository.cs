using Microsoft.EntityFrameworkCore;
using SmartDairy.Context;
using SmartDairy.Entities;
using SmartDairy.Interface;

namespace SmartDairy.Repository
{
    public class MilkCollectionRepository : IMilkCollectionRepository
    {
        private readonly SmartContext _context;

        public MilkCollectionRepository(SmartContext context)
        {
            _context = context;
        }
        public  async Task AddAsync(MilkCollection collection)
        {
            _context.MilkCollections.Add(collection);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _context.MilkCollections.FindAsync(id);

            if (data != null)
            {
                _context.MilkCollections.Remove(data);
                await _context.SaveChangesAsync();
            }
        }

        public async  Task<List<MilkCollection>> GetAllAsync()
        {
            return await _context.MilkCollections
                .Include(x => x.Farmer)
                .ToListAsync();
        }

        public async Task<MilkCollection?> GetByIdAsync(int id)
        {
            return await _context.MilkCollections
                .Include(x => x.Farmer)
                .FirstOrDefaultAsync(x => x.CollectionId == id);
        }

        public  async Task UpdateAsync(MilkCollection collection)
        {
            var data = await _context.MilkCollections.FindAsync(collection.CollectionId);

            if (data != null)
            {
                data.FarmerId = collection.FarmerId;
                data.CollectionDate = collection.CollectionDate;
                data.Shift = collection.Shift;
                data.AnimalType = collection.AnimalType;
                data.Liters = collection.Liters;
                data.Fat = collection.Fat;
                data.SNF = collection.SNF;
                data.Rate = collection.Rate;
                data.Amount = collection.Amount;

                await _context.SaveChangesAsync();
            }
        }
    }
}
