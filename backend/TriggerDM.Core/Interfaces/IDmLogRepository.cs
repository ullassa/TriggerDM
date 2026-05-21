namespace TriggerDM.Core.Interfaces;

using TriggerDM.Core.Entities;

public interface IDmLogRepository
{
    Task<DmLog> GetByIdAsync(Guid id);
    Task<IEnumerable<DmLog>> GetByAutomationAsync(Guid automationId, int pageNumber, int pageSize);
    Task<IEnumerable<DmLog>> GetByUserAsync(Guid userId, int pageNumber, int pageSize);
    Task<DmLog> CreateAsync(DmLog log);
    Task<int> GetSuccessCountAsync(Guid automationId);
    Task<int> GetFailureCountAsync(Guid automationId);
    Task<int> GetMonthlyDmCountAsync(Guid userId);
}
