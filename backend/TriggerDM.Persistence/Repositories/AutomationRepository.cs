namespace TriggerDM.Persistence.Repositories;

using Microsoft.EntityFrameworkCore;
using TriggerDM.Core.Entities;
using TriggerDM.Core.Interfaces;
using TriggerDM.Persistence.Data;

public class AutomationRepository : IAutomationRepository
{
    private readonly TriggerDMDbContext _context;

    public AutomationRepository(TriggerDMDbContext context)
    {
        _context = context;
    }

    public async Task<Automation> GetByIdAsync(Guid id)
    {
        return await _context.Automations
            .Include(a => a.Keywords)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<IEnumerable<Automation>> GetByUserAsync(Guid userId)
    {
        return await _context.Automations
            .Where(a => a.UserId == userId)
            .Include(a => a.Keywords)
            .ToListAsync();
    }

    public async Task<IEnumerable<Automation>> GetByInstagramAccountAsync(Guid accountId)
    {
        return await _context.Automations
            .Where(a => a.InstagramAccountId == accountId)
            .Include(a => a.Keywords)
            .ToListAsync();
    }

    public async Task<IEnumerable<Automation>> GetActiveAutomationsAsync(Guid userId)
    {
        return await _context.Automations
            .Where(a => a.UserId == userId && a.IsActive)
            .Include(a => a.Keywords)
            .ToListAsync();
    }

    public async Task<Automation> CreateAsync(Automation automation)
    {
        _context.Automations.Add(automation);
        await _context.SaveChangesAsync();
        return automation;
    }

    public async Task<Automation> UpdateAsync(Automation automation)
    {
        _context.Automations.Update(automation);
        await _context.SaveChangesAsync();
        return automation;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var automation = await GetByIdAsync(id);
        if (automation == null) return false;

        _context.Automations.Remove(automation);
        await _context.SaveChangesAsync();
        return true;
    }
}
