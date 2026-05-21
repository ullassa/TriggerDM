namespace TriggerDM.Core.Interfaces;

using TriggerDM.Core.DTOs;

public interface IPaymentService
{
    Task<(string OrderId, string Amount, string Currency)> InitiatePaymentAsync(Guid userId, Guid subscriptionId);
    Task<(bool Success, string Message)> VerifyPaymentAsync(string razorpayOrderId, string razorpayPaymentId, string razorpaySignature);
    Task<IEnumerable<SubscriptionDto>> GetAllSubscriptionsAsync();
}
