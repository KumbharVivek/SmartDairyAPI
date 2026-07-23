using Microsoft.EntityFrameworkCore;
using SmartDairy.Context;
using SmartDairy.Entities;
using SmartDairy.Interface;

namespace SmartDairy.Repository
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly SmartContext _context;

        public PaymentRepository(SmartContext context)
        {
            _context = context;
        }

        public async Task<List<Payment>> GetAllAsync()
        {
            return await _context.Payments
                .Include(x => x.Farmer)
                .ToListAsync();
        }

        public async Task<Payment?> GetByIdAsync(int id)
        {
            return await _context.Payments
                .Include(x => x.Farmer)
                .FirstOrDefaultAsync(x => x.PaymentId == id);
        }

        public async Task<Payment> AddAsync(Payment payment)
        {
            await _context.Payments.AddAsync(payment);
            await _context.SaveChangesAsync();
            return payment;
        }

        public async Task<bool> UpdateAsync(Payment payment)
        {
            _context.Payments.Update(payment);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var payment = await _context.Payments.FindAsync(id);

            if (payment == null)
                return false;

            _context.Payments.Remove(payment);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}