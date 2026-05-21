namespace TriggerDM.Core.Entities;

public class Automation : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid InstagramAccountId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string AutoReplyMessage { get; set; }
    public string OptionalLink { get; set; }
    public bool IsActive { get; set; }
    public bool UseAIOptimization { get; set; }
    public int TriggerCount { get; set; }
    public int SuccessCount { get; set; }
    public int FailureCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Relationships
    public User User { get; set; }
    public InstagramAccount InstagramAccount { get; set; }
    public ICollection<AutomationKeyword> Keywords { get; set; } = new List<AutomationKeyword>();
    public ICollection<DmLog> DmLogs { get; set; } = new List<DmLog>();
}
