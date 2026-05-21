namespace TriggerDM.Core.Entities;

public class User : BaseEntity
{
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string ProfileImageUrl { get; set; }
    public bool IsEmailVerified { get; set; }
    public DateTime? EmailVerifiedAt { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Foreign Keys & Relationships
    public Guid? SubscriptionId { get; set; }
    public Subscription Subscription { get; set; }
    
    public ICollection<InstagramAccount> InstagramAccounts { get; set; } = new List<InstagramAccount>();
    public ICollection<Automation> Automations { get; set; } = new List<Automation>();
    public ICollection<UsageTracking> UsageTrackings { get; set; } = new List<UsageTracking>();
}
