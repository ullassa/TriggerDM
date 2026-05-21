namespace TriggerDM.Core.Entities;

public class AutomationKeyword : BaseEntity
{
    public Guid AutomationId { get; set; }
    public string Keyword { get; set; }
    public bool CaseSensitive { get; set; }
    public int MatchCount { get; set; }
    public DateTime CreatedAt { get; set; }

    // Relationships
    public Automation Automation { get; set; }
}
