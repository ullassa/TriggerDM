namespace TriggerDM.Persistence.Repositories;

using Microsoft.EntityFrameworkCore;
using TriggerDM.Core.Entities;
using TriggerDM.Core.Interfaces;
using TriggerDM.Persistence.Data;

public class PaymentRepository : IPaymentRepository
{
    private readonly TriggerDMDbContext _context;

    public PaymentRepository(TriggerDMDbContext context)
    {
        _context = context;
    }

    public async Task<Payment> GetByIdAsync(Guid id)
    {
        return await _context.Payments
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Payment> GetByRazorpayOrderIdAsync(string orderId)
    {
        return await _context.Payments
            .FirstOrDefaultAsync(p => p.RazorpayOrderId == orderId);
    }

    public async Task<Payment> CreateAsync(Payment payment)
    {
        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();
        return payment;
    }

    public async Task<Payment> UpdateAsync(Payment payment)
    {
        _context.Payments.Update(payment);
        await _context.SaveChangesAsync();
        return payment;
    }

    public async Task<IEnumerable<Payment>> GetByUserAsync(Guid userId)
    {
        return await _context.Payments
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }
}
