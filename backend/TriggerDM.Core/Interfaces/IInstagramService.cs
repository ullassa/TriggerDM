namespace TriggerDM.Core.Interfaces;

using TriggerDM.Core.DTOs;

public interface IInstagramService
{
    Task<InstagramAccountDto> ConnectAccountAsync(Guid userId, string accessToken, string instagramUserId);
    Task<InstagramAccountDto> GetAccountDetailsAsync(string accessToken);
    Task<bool> SendDmAsync(string recipientUserId, string message, string accessToken);
    Task<bool> RefreshAccessTokenAsync(Guid accountId);
    Task<(bool Success, string AuthUrl)> GetOAuthUrlAsync();
}
