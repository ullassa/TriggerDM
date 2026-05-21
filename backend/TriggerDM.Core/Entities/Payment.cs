namespace TriggerDM.Core.Entities;

public class Payment : BaseEntity
{
    public Guid SubscriptionId { get; set; }
    public Guid UserId { get; set; }
    public string RazorpayOrderId { get; set; }
    public string RazorpayPaymentId { get; set; }
    public decimal AmountInPaise { get; set; }
    public string Currency { get; set; }
    public string Status { get; set; } // pending, completed, failed
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Relationships
    public Subscription Subscription { get; set; }
    public User User { get; set; }
}
