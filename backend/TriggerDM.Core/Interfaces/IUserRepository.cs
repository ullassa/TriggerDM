namespace TriggerDM.Core.Interfaces;

using TriggerDM.Core.Entities;

public interface IUserRepository
{
    Task<User> GetByIdAsync(Guid id);
    Task<User> GetByEmailAsync(string email);
    Task<User> CreateAsync(User user);
    Task<User> UpdateAsync(User user);
    Task<bool> DeleteAsync(Guid id);
    Task<IEnumerable<User>> GetAllAsync();
}
