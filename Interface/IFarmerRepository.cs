using SmartDairy.Entities;

namespace SmartDairy.Interface
{
    public interface IFarmerRepository
    {
        Task<List<Farmer>> GetAllAsync();
        Task<Farmer?> GetByIdAsync(int id);
        Task AddAsync(Farmer farmer);
        Task UpdateAsync(Farmer farmer);
        Task DeleteAsync(int id);
    }
}
