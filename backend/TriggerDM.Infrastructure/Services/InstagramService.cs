namespace TriggerDM.Infrastructure.Services;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TriggerDM.Core.DTOs;
using TriggerDM.Core.Entities;
using TriggerDM.Core.Interfaces;
using System.Net.Http.Json;

public class InstagramService : IInstagramService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly IInstagramAccountRepository _accountRepository;
    private readonly ILogger<InstagramService> _logger;

    private const string MetaGraphApiUrl = "https://graph.instagram.com";

    public InstagramService(
        HttpClient httpClient,
        IConfiguration configuration,
        IInstagramAccountRepository accountRepository,
        ILogger<InstagramService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _accountRepository = accountRepository;
        _logger = logger;
    }

    public async Task<InstagramAccountDto> ConnectAccountAsync(Guid userId, string accessToken, string instagramUserId)
    {
        try
        {
            // Fetch account details from Instagram Graph API
            var accountDetails = await GetAccountDetailsAsync(accessToken);
            if (accountDetails == null)
            {
                throw new Exception("Failed to fetch Instagram account details");
            }

            var account = new InstagramAccount
            {
                UserId = userId,
                InstagramUserId = instagramUserId,
                Username = accountDetails.Username,
                DisplayName = accountDetails.DisplayName,
                AccessToken = accessToken,
                ProfilePictureUrl = accountDetails.ProfilePictureUrl,
                FollowersCount = accountDetails.FollowersCount,
                IsActive = true,
                IsVerified = false,
                ConnectedAt = DateTime.UtcNow
            };

            var createdAccount = await _accountRepository.CreateAsync(account);
            _logger.LogInformation($"Instagram account connected for user {userId}");

            return MapToDto(createdAccount);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error connecting Instagram account: {ex.Message}");
            throw;
        }
    }

    public async Task<InstagramAccountDto> GetAccountDetailsAsync(string accessToken)
    {
        try
        {
            var response = await _httpClient.GetAsync(
                $"{MetaGraphApiUrl}/me?fields=id,username,name,profile_picture_url,followers_count&access_token={accessToken}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsAsync<dynamic>();
                return new InstagramAccountDto
                {
                    Username = content.username,
                    DisplayName = content.name,
                    ProfilePictureUrl = content.profile_picture_url,
                    FollowersCount = content.followers_count
                };
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting Instagram account details: {ex.Message}");
            return null;
        }
    }

    public async Task<bool> SendDmAsync(string recipientUserId, string message, string accessToken)
    {
        try
        {
            var payload = new
            {
                recipient = new { id = recipientUserId },
                message = new { text = message }
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"{MetaGraphApiUrl}/me/messages?access_token={accessToken}",
                payload);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation($"DM sent to {recipientUserId}");
                return true;
            }

            _logger.LogWarning($"Failed to send DM: {response.StatusCode}");
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error sending DM: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> RefreshAccessTokenAsync(Guid accountId)
    {
        // TODO: Implement token refresh logic
        return await Task.FromResult(true);
    }

    public async Task<(bool Success, string AuthUrl)> GetOAuthUrlAsync()
    {
        try
        {
            var appId = _configuration["Instagram:AppId"];
            var redirectUri = _configuration["Instagram:RedirectUri"];
            var scope = "instagram_business_management,instagram_graph_user_media";

            var authUrl = $"https://api.instagram.com/oauth/authorize?" +
                $"client_id={appId}" +
                $"&redirect_uri={Uri.EscapeDataString(redirectUri)}" +
                $"&scope={Uri.EscapeDataString(scope)}" +
                $"&response_type=code";

            return (true, authUrl);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error generating OAuth URL: {ex.Message}");
            return (false, null);
        }
    }

    private InstagramAccountDto MapToDto(InstagramAccount account)
    {
        return new InstagramAccountDto
        {
            Id = account.Id,
            Username = account.Username,
            DisplayName = account.DisplayName,
            ProfilePictureUrl = account.ProfilePictureUrl,
            FollowersCount = account.FollowersCount,
            IsActive = account.IsActive,
            IsVerified = account.IsVerified,
            ConnectedAt = account.ConnectedAt
        };
    }
}
