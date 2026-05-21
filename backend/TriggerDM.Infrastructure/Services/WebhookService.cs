namespace TriggerDM.Infrastructure.Services;

using System.Text;
using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TriggerDM.Core.Interfaces;
using TriggerDM.Core.Entities;
using Newtonsoft.Json.Linq;

public class WebhookService : IWebhookService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<WebhookService> _logger;
    private readonly IAutomationRepository _automationRepository;
    private readonly IInstagramAccountRepository _instagramAccountRepository;
    private readonly IDmLogRepository _dmLogRepository;
    private readonly IInstagramService _instagramService;

    public WebhookService(
        IConfiguration configuration,
        ILogger<WebhookService> logger,
        IAutomationRepository automationRepository,
        IInstagramAccountRepository instagramAccountRepository,
        IDmLogRepository dmLogRepository,
        IInstagramService instagramService)
    {
        _configuration = configuration;
        _logger = logger;
        _automationRepository = automationRepository;
        _instagramAccountRepository = instagramAccountRepository;
        _dmLogRepository = dmLogRepository;
        _instagramService = instagramService;
    }

    public async Task<bool> ProcessCommentWebhookAsync(string payload, string signatureHeader)
    {
        try
        {
            // Verify webhook signature
            if (!await VerifyWebhookSignatureAsync(payload, signatureHeader))
            {
                _logger.LogWarning("Invalid webhook signature");
                return false;
            }

            var webhookData = JObject.Parse(payload);
            var entry = webhookData["entry"]?[0];
            var messaging = entry?["messaging"]?[0];

            if (messaging == null)
            {
                _logger.LogWarning("Invalid webhook payload structure");
                return false;
            }

            // Extract comment data
            var senderId = messaging["sender"]?["id"]?.ToString();
            var senderUsername = messaging["sender"]?["username"]?.ToString();
            var commentText = messaging["message"]?["text"]?.ToString();
            var mediaId = messaging["object"]?["id"]?.ToString();

            // Match against automations
            var automations = await _automationRepository.GetActiveAutomationsAsync(Guid.Empty);

            foreach (var automation in automations)
            {
                foreach (var keyword in automation.Keywords)
                {
                    if (commentText?.ToLower().Contains(keyword.Keyword.ToLower()) ?? false)
                    {
                        // Send auto DM
                        var account = await _instagramAccountRepository.GetByIdAsync(automation.InstagramAccountId);
                        if (account != null)
                        {
                            var dmSent = await _instagramService.SendDmAsync(senderId, automation.AutoReplyMessage, account.AccessToken);

                            // Log the DM
                            var dmLog = new DmLog
                            {
                                UserId = automation.UserId,
                                InstagramAccountId = automation.InstagramAccountId,
                                AutomationId = automation.Id,
                                InstaUserIdFrom = senderId,
                                InstaUsernameFrom = senderUsername ?? "unknown",
                                MessageSent = automation.AutoReplyMessage,
                                IsSuccess = dmSent,
                                CommentId = mediaId,
                                RetryCount = 0,
                                SentAt = DateTime.UtcNow
                            };

                            await _dmLogRepository.CreateAsync(dmLog);

                            // Update automation stats
                            automation.TriggerCount++;
                            if (dmSent)
                            {
                                automation.SuccessCount++;
                            }
                            else
                            {
                                automation.FailureCount++;
                            }
                            await _automationRepository.UpdateAsync(automation);
                        }
                    }
                }
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error processing webhook: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> VerifyWebhookSignatureAsync(string payload, string signature)
    {
        try
        {
            var webhookSecret = _configuration["Webhooks:Secret"];
            var expectedSignature = "sha256=" + ComputeHmacSha256(payload, webhookSecret);
            
            return signature == expectedSignature;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error verifying webhook signature: {ex.Message}");
            return false;
        }
    }

    public async Task<string> GenerateWebhookVerifyTokenAsync()
    {
        var token = Guid.NewGuid().ToString();
        // TODO: Store token in configuration/database
        return token;
    }

    public async Task<(bool IsValid, string Challenge)> HandleWebhookChallengeAsync(string mode, string challenge, string verifyToken)
    {
        try
        {
            var expectedToken = _configuration["Webhooks:VerifyToken"];
            
            if (mode == "subscribe" && verifyToken == expectedToken)
            {
                _logger.LogInformation("Webhook challenge verified");
                return (true, challenge);
            }

            return (false, null);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error handling webhook challenge: {ex.Message}");
            return (false, null);
        }
    }

    private string ComputeHmacSha256(string data, string key)
    {
        using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key)))
        {
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }
    }
}
