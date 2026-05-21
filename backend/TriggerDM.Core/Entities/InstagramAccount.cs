namespace TriggerDM.Core.Entities;

public class InstagramAccount : BaseEntity
{
    public Guid UserId { get; set; }
    public string InstagramUserId { get; set; }
    public string Username { get; set; }
    public string DisplayName { get; set; }
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
    public DateTime TokenExpiresAt { get; set; }
    public string ProfilePictureUrl { get; set; }
    public int FollowersCount { get; set; }
    public bool IsActive { get; set; }
    public bool IsVerified { get; set; }
    public DateTime ConnectedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Relationships
    public User User { get; set; }
    public ICollection<Automation> Automations { get; set; } = new List<Automation>();
    public ICollection<DmLog> DmLogs { get; set; } = new List<DmLog>();
}
