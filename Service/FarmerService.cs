using SmartDairy.Entities;
using SmartDairy.Interface;

namespace SmartDairy.Service
{
    public class FarmerService : IFarmerService
    {
        private readonly IFarmerRepository _repository;
        public FarmerService(IFarmerRepository repository)
        {
            _repository = repository;
        }
        public async Task<Farmer> AddAsync(Farmer farmer)
        {
            await _repository.AddAsync(farmer);
            return farmer;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var data = await _repository.GetByIdAsync(id);

            if (data == null)
                return false;

            await _repository.DeleteAsync(id);
            return true;
        }

        public async Task<List<Farmer>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public  async Task<Farmer?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<bool> UpdateAsync(Farmer farmer)
        {
            var data = await _repository.GetByIdAsync(farmer.FarmerId);

            if (data == null)
                return false;

            await _repository.UpdateAsync(farmer);
            return true;
        }
    }
}
