namespace TriggerDM.Core.Entities;

public class Subscription : BaseEntity
{
    public string PlanName { get; set; }
    public int MaxDmsPerMonth { get; set; }
    public int MaxAutomations { get; set; }
    public decimal PriceInPaise { get; set; }
    public bool IsActive { get; set; }
    public string RazorpayPlanId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Relationships
    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
