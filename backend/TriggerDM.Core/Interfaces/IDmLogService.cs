namespace TriggerDM.Core.Interfaces;

using TriggerDM.Core.DTOs;

public interface IDmLogService
{
    Task<DmLogDto> LogDmAsync(Guid userId, Guid automationId, string recipientUsername, string message, bool isSuccess, string errorMessage = null);
    Task<IEnumerable<DmLogDto>> GetLogsAsync(Guid userId, int pageNumber, int pageSize);
    Task<IEnumerable<DmLogDto>> GetAutomationLogsAsync(Guid automationId, int pageNumber, int pageSize);
}
