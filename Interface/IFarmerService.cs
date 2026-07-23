using SmartDairy.Entities;

namespace SmartDairy.Interface
{
    public interface IFarmerService
    {
        Task<List<Farmer>> GetAllAsync();
        Task<Farmer?> GetByIdAsync(int id);
        Task<Farmer> AddAsync(Farmer farmer);
        Task<bool> UpdateAsync(Farmer farmer);
        Task<bool> DeleteAsync(int id);
    }
}
