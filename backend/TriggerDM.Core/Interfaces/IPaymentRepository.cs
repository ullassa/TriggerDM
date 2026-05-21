namespace TriggerDM.Core.Interfaces;

using TriggerDM.Core.Entities;

public interface IPaymentRepository
{
    Task<Payment> GetByIdAsync(Guid id);
    Task<Payment> GetByRazorpayOrderIdAsync(string orderId);
    Task<Payment> CreateAsync(Payment payment);
    Task<Payment> UpdateAsync(Payment payment);
    Task<IEnumerable<Payment>> GetByUserAsync(Guid userId);
}
