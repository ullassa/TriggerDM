namespace TriggerDM.Core.Interfaces;

using TriggerDM.Core.Entities;

public interface ISubscriptionRepository
{
    Task<Subscription> GetByIdAsync(Guid id);
    Task<Subscription> GetByNameAsync(string planName);
    Task<IEnumerable<Subscription>> GetAllAsync();
}
