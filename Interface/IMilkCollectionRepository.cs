using SmartDairy.Entities;

namespace SmartDairy.Interface
{
    public interface IMilkCollectionRepository
    {
        Task<List<MilkCollection>> GetAllAsync();
        Task<MilkCollection?> GetByIdAsync(int id);
        Task AddAsync(MilkCollection collection);
        Task UpdateAsync(MilkCollection collection);
        Task DeleteAsync(int id);
    }
}
