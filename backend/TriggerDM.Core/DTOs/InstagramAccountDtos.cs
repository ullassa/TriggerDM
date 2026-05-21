namespace TriggerDM.Core.DTOs;

public class InstagramAccountDto
{
    public Guid Id { get; set; }
    public string Username { get; set; }
    public string DisplayName { get; set; }
    public string ProfilePictureUrl { get; set; }
    public int FollowersCount { get; set; }
    public bool IsActive { get; set; }
    public bool IsVerified { get; set; }
    public DateTime ConnectedAt { get; set; }
}

public class CreateInstagramAccountRequest
{
    public string AccessToken { get; set; }
    public string InstagramUserId { get; set; }
}
