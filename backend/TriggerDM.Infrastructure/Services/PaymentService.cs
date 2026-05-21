namespace TriggerDM.Infrastructure.Services;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TriggerDM.Core.DTOs;
using TriggerDM.Core.Entities;
using TriggerDM.Core.Interfaces;
using System.Security.Cryptography;
using System.Text;

public class PaymentService : IPaymentService
{
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IConfiguration _configuration;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(
        ISubscriptionRepository subscriptionRepository,
        IPaymentRepository paymentRepository,
        IConfiguration configuration,
        ILogger<PaymentService> logger)
    {
        _subscriptionRepository = subscriptionRepository;
        _paymentRepository = paymentRepository;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<(string OrderId, string Amount, string Currency)> InitiatePaymentAsync(Guid userId, Guid subscriptionId)
    {
        try
        {
            var subscription = await _subscriptionRepository.GetByIdAsync(subscriptionId);
            if (subscription == null)
            {
                throw new Exception("Subscription not found");
            }

            // TODO: Call Razorpay API to create order
            var orderId = Guid.NewGuid().ToString();
            
            var payment = new Payment
            {
                SubscriptionId = subscriptionId,
                UserId = userId,
                RazorpayOrderId = orderId,
                AmountInPaise = subscription.PriceInPaise,
                Currency = "INR",
                Status = "pending",
                CreatedAt = DateTime.UtcNow
            };

            await _paymentRepository.CreateAsync(payment);
            _logger.LogInformation($"Payment initiated: {orderId} for user {userId}");

            return (orderId, subscription.PriceInPaise.ToString(), "INR");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error initiating payment: {ex.Message}");
            throw;
        }
    }

    public async Task<(bool Success, string Message)> VerifyPaymentAsync(string razorpayOrderId, string razorpayPaymentId, string razorpaySignature)
    {
        try
        {
            var payment = await _paymentRepository.GetByRazorpayOrderIdAsync(razorpayOrderId);
            if (payment == null)
            {
                return (false, "Payment not found");
            }

            // Verify signature
            var isValid = VerifyRazorpaySignature(razorpayOrderId, razorpayPaymentId, razorpaySignature);
            
            if (isValid)
            {
                payment.RazorpayPaymentId = razorpayPaymentId;
                payment.Status = "completed";
                payment.UpdatedAt = DateTime.UtcNow;
                await _paymentRepository.UpdateAsync(payment);

                _logger.LogInformation($"Payment verified: {razorpayOrderId}");
                return (true, "Payment verified successfully");
            }

            return (false, "Invalid payment signature");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error verifying payment: {ex.Message}");
            return (false, ex.Message);
        }
    }

    public async Task<IEnumerable<SubscriptionDto>> GetAllSubscriptionsAsync()
    {
        var subscriptions = await _subscriptionRepository.GetAllAsync();
        return subscriptions.Select(s => new SubscriptionDto
        {
            Id = s.Id,
            PlanName = s.PlanName,
            MaxDmsPerMonth = s.MaxDmsPerMonth,
            MaxAutomations = s.MaxAutomations,
            PriceInPaise = s.PriceInPaise
        });
    }

    private bool VerifyRazorpaySignature(string orderId, string paymentId, string signature)
    {
        try
        {
            var keySecret = _configuration["Razorpay:KeySecret"];
            var signatureInput = $"{orderId}|{paymentId}";
            
            var key = Encoding.UTF8.GetBytes(keySecret);
            using (var hmacsha256 = new HMACSHA256(key))
            {
                var hash = hmacsha256.ComputeHash(Encoding.UTF8.GetBytes(signatureInput));
                var computedSignature = BitConverter.ToString(hash).Replace("-", "").ToLower();
                return computedSignature == signature;
            }
        }
        catch
        {
            return false;
        }
    }
}
