namespace TriggerDM.Core.Entities;

public class UsageTracking : BaseEntity
{
    public Guid UserId { get; set; }
    public int DmsSentThisMonth { get; set; }
    public int AutomationsCreated { get; set; }
    public int ActiveAutomations { get; set; }
    public DateTime BillingCycleStart { get; set; }
    public DateTime BillingCycleEnd { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Relationships
    public User User { get; set; }
}
