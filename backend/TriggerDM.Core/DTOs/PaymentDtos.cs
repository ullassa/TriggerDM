namespace TriggerDM.Core.DTOs;

public class SubscriptionDto
{
    public Guid Id { get; set; }
    public string PlanName { get; set; }
    public int MaxDmsPerMonth { get; set; }
    public int MaxAutomations { get; set; }
    public decimal PriceInPaise { get; set; }
}

public class PaymentInitiateRequest
{
    public Guid SubscriptionId { get; set; }
}

public class PaymentVerifyRequest
{
    public string RazorpayOrderId { get; set; }
    public string RazorpayPaymentId { get; set; }
    public string RazorpaySignature { get; set; }
}
