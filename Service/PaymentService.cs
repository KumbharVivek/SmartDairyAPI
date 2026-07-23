using SmartDairy.Entities;
using SmartDairy.Interface;

namespace SmartDairy.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _repository;

        public PaymentService(IPaymentRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Payment>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Payment?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Payment> AddAsync(Payment payment)
        {
            return await _repository.AddAsync(payment);
        }

        public async Task<bool> UpdateAsync(Payment payment)
        {
            return await _repository.UpdateAsync(payment);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}