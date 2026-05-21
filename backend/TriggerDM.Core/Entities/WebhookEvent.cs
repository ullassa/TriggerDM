namespace TriggerDM.Core.Entities;

public class WebhookEvent : BaseEntity
{
    public Guid UserId { get; set; }
    public string EventType { get; set; }
    public string PayloadJson { get; set; }
    public bool IsProcessed { get; set; }
    public string ProcessingError { get; set; }
    public DateTime ReceivedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }

    // Relationships
    public User User { get; set; }
}
