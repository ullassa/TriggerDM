namespace TriggerDM.Core.Interfaces;

public interface IAuthService
{
    Task<(bool Success, string Message, object Data)> RegisterAsync(string email, string password, string firstName, string lastName);
    Task<(bool Success, string Message, string AccessToken, string RefreshToken, object User)> LoginAsync(string email, string password);
    Task<(bool Success, string Message, string AccessToken)> RefreshTokenAsync(string refreshToken);
    Task<bool> ValidateTokenAsync(string token);
}
