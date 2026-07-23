using SmartDairy.Entities;

namespace SmartDairy.Interface
{
    public interface IMilkCollectionService
    {
        Task<List<MilkCollection>> GetAllAsync();
        Task<MilkCollection?> GetByIdAsync(int id);
        Task<MilkCollection> AddAsync(MilkCollection collection);
        Task<bool> UpdateAsync(MilkCollection collection);
        Task<bool> DeleteAsync(int id);
    }
}
