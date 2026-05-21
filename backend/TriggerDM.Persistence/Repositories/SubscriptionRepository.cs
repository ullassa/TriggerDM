namespace TriggerDM.Persistence.Repositories;

using Microsoft.EntityFrameworkCore;
using TriggerDM.Core.Entities;
using TriggerDM.Core.Interfaces;
using TriggerDM.Persistence.Data;

public class SubscriptionRepository : ISubscriptionRepository
{
    private readonly TriggerDMDbContext _context;

    public SubscriptionRepository(TriggerDMDbContext context)
    {
        _context = context;
    }

    public async Task<Subscription> GetByIdAsync(Guid id)
    {
        return await _context.Subscriptions
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Subscription> GetByNameAsync(string planName)
    {
        return await _context.Subscriptions
            .FirstOrDefaultAsync(s => s.PlanName.ToLower() == planName.ToLower());
    }

    public async Task<IEnumerable<Subscription>> GetAllAsync()
    {
        return await _context.Subscriptions
            .Where(s => s.IsActive)
            .ToListAsync();
    }
}
