namespace TriggerDM.Core.Interfaces;

using TriggerDM.Core.DTOs;

public interface IWebhookService
{
    Task<bool> ProcessCommentWebhookAsync(string payload, string signatureHeader);
    Task<bool> VerifyWebhookSignatureAsync(string payload, string signature);
    Task<string> GenerateWebhookVerifyTokenAsync();
    Task<(bool IsValid, string Challenge)> HandleWebhookChallengeAsync(string mode, string challenge, string verifyToken);
}
