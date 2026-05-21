namespace TriggerDM.Core.Entities;

public class DmLog : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid InstagramAccountId { get; set; }
    public Guid AutomationId { get; set; }
    public string InstaUserIdFrom { get; set; }
    public string InstaUsernameFrom { get; set; }
    public string MessageSent { get; set; }
    public bool IsSuccess { get; set; }
    public string ErrorMessage { get; set; }
    public string CommentId { get; set; }
    public string PostId { get; set; }
    public int RetryCount { get; set; }
    public DateTime SentAt { get; set; }

    // Relationships
    public User User { get; set; }
    public InstagramAccount InstagramAccount { get; set; }
    public Automation Automation { get; set; }
}
