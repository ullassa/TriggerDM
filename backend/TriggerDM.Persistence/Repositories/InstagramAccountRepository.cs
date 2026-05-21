namespace TriggerDM.Persistence.Repositories;

using Microsoft.EntityFrameworkCore;
using TriggerDM.Core.Entities;
using TriggerDM.Core.Interfaces;
using TriggerDM.Persistence.Data;

public class InstagramAccountRepository : IInstagramAccountRepository
{
    private readonly TriggerDMDbContext _context;

    public InstagramAccountRepository(TriggerDMDbContext context)
    {
        _context = context;
    }

    public async Task<InstagramAccount> GetByIdAsync(Guid id)
    {
        return await _context.InstagramAccounts
            .FirstOrDefaultAsync(ia => ia.Id == id);
    }

    public async Task<InstagramAccount> GetByUserIdAsync(Guid userId)
    {
        return await _context.InstagramAccounts
            .FirstOrDefaultAsync(ia => ia.UserId == userId);
    }

    public async Task<InstagramAccount> GetByInstagramUserIdAsync(string instagramUserId)
    {
        return await _context.InstagramAccounts
            .FirstOrDefaultAsync(ia => ia.InstagramUserId == instagramUserId);
    }

    public async Task<IEnumerable<InstagramAccount>> GetByUserAsync(Guid userId)
    {
        return await _context.InstagramAccounts
            .Where(ia => ia.UserId == userId)
            .ToListAsync();
    }

    public async Task<InstagramAccount> CreateAsync(InstagramAccount account)
    {
        _context.InstagramAccounts.Add(account);
        await _context.SaveChangesAsync();
        return account;
    }

    public async Task<InstagramAccount> UpdateAsync(InstagramAccount account)
    {
        _context.InstagramAccounts.Update(account);
        await _context.SaveChangesAsync();
        return account;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var account = await GetByIdAsync(id);
        if (account == null) return false;

        _context.InstagramAccounts.Remove(account);
        await _context.SaveChangesAsync();
        return true;
    }
}
