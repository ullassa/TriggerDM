namespace TriggerDM.Core.Interfaces;

using TriggerDM.Core.Entities;

public interface IInstagramAccountRepository
{
    Task<InstagramAccount> GetByIdAsync(Guid id);
    Task<InstagramAccount> GetByUserIdAsync(Guid userId);
    Task<InstagramAccount> GetByInstagramUserIdAsync(string instagramUserId);
    Task<IEnumerable<InstagramAccount>> GetByUserAsync(Guid userId);
    Task<InstagramAccount> CreateAsync(InstagramAccount account);
    Task<InstagramAccount> UpdateAsync(InstagramAccount account);
    Task<bool> DeleteAsync(Guid id);
}
