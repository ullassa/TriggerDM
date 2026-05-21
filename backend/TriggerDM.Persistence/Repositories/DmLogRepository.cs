namespace TriggerDM.Persistence.Repositories;

using Microsoft.EntityFrameworkCore;
using TriggerDM.Core.Entities;
using TriggerDM.Core.Interfaces;
using TriggerDM.Persistence.Data;

public class DmLogRepository : IDmLogRepository
{
    private readonly TriggerDMDbContext _context;

    public DmLogRepository(TriggerDMDbContext context)
    {
        _context = context;
    }

    public async Task<DmLog> GetByIdAsync(Guid id)
    {
        return await _context.DmLogs
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<IEnumerable<DmLog>> GetByAutomationAsync(Guid automationId, int pageNumber, int pageSize)
    {
        return await _context.DmLogs
            .Where(d => d.AutomationId == automationId)
            .OrderByDescending(d => d.SentAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<IEnumerable<DmLog>> GetByUserAsync(Guid userId, int pageNumber, int pageSize)
    {
        return await _context.DmLogs
            .Where(d => d.UserId == userId)
            .OrderByDescending(d => d.SentAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<DmLog> CreateAsync(DmLog log)
    {
        _context.DmLogs.Add(log);
        await _context.SaveChangesAsync();
        return log;
    }

    public async Task<int> GetSuccessCountAsync(Guid automationId)
    {
        return await _context.DmLogs
            .Where(d => d.AutomationId == automationId && d.IsSuccess)
            .CountAsync();
    }

    public async Task<int> GetFailureCountAsync(Guid automationId)
    {
        return await _context.DmLogs
            .Where(d => d.AutomationId == automationId && !d.IsSuccess)
            .CountAsync();
    }

    public async Task<int> GetMonthlyDmCountAsync(Guid userId)
    {
        var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        return await _context.DmLogs
            .Where(d => d.UserId == userId && d.SentAt >= startOfMonth && d.IsSuccess)
            .CountAsync();
    }
}
