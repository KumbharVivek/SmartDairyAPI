using SmartDairy.Entities;
using SmartDairy.Interface;

namespace SmartDairy.Service
{
    public class MilkCollectionService : IMilkCollectionService
    {
        private readonly IMilkCollectionRepository _repository;

        public MilkCollectionService(IMilkCollectionRepository repository)
        {
            _repository = repository;
        }
        public async Task<MilkCollection> AddAsync(MilkCollection collection)
        {
            collection.Amount = collection.Liters * collection.Rate;

            await _repository.AddAsync(collection);

            return collection;
        }

        public  async Task<bool> DeleteAsync(int id)
        {
            var data = await _repository.GetByIdAsync(id);

            if (data == null)
                return false;

            await _repository.DeleteAsync(id);

            return true;
        }

        public async Task<List<MilkCollection>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public  async Task<MilkCollection?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<bool> UpdateAsync(MilkCollection collection)
        {
            var data = await _repository.GetByIdAsync(collection.CollectionId);

            if (data == null)
                return false;

            // Amount Auto Calculate
            collection.Amount = collection.Liters * collection.Rate;

            await _repository.UpdateAsync(collection);

            return true;
        }
    }
}
