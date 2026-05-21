namespace TriggerDM.Core.Interfaces;

using TriggerDM.Core.Entities;
using TriggerDM.Core.DTOs;

public interface IAutomationRepository
{
    Task<Automation> GetByIdAsync(Guid id);
    Task<IEnumerable<Automation>> GetByUserAsync(Guid userId);
    Task<IEnumerable<Automation>> GetByInstagramAccountAsync(Guid accountId);
    Task<Automation> CreateAsync(Automation automation);
    Task<Automation> UpdateAsync(Automation automation);
    Task<bool> DeleteAsync(Guid id);
    Task<IEnumerable<Automation>> GetActiveAutomationsAsync(Guid userId);
}
