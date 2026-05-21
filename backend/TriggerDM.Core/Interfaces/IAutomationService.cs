namespace TriggerDM.Core.Interfaces;

using TriggerDM.Core.DTOs;

public interface IAutomationService
{
    Task<AutomationDto> CreateAsync(Guid userId, CreateAutomationRequest request);
    Task<AutomationDto> GetByIdAsync(Guid id, Guid userId);
    Task<IEnumerable<AutomationDto>> GetUserAutomationsAsync(Guid userId);
    Task<AutomationDto> UpdateAsync(Guid id, Guid userId, UpdateAutomationRequest request);
    Task<bool> DeleteAsync(Guid id, Guid userId);
    Task<bool> ToggleActiveAsync(Guid id, Guid userId);
    Task<DashboardStatsDto> GetDashboardStatsAsync(Guid userId);
}
