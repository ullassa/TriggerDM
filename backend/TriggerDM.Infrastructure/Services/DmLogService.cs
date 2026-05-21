namespace TriggerDM.Infrastructure.Services;

using AutoMapper;
using Microsoft.Extensions.Logging;
using TriggerDM.Core.DTOs;
using TriggerDM.Core.Entities;
using TriggerDM.Core.Interfaces;

public class DmLogService : IDmLogService
{
    private readonly IDmLogRepository _dmLogRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<DmLogService> _logger;

    public DmLogService(IDmLogRepository dmLogRepository, IMapper mapper, ILogger<DmLogService> logger)
    {
        _dmLogRepository = dmLogRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<DmLogDto> LogDmAsync(Guid userId, Guid automationId, string recipientUsername, string message, bool isSuccess, string errorMessage = null)
    {
        try
        {
            var dmLog = new DmLog
            {
                UserId = userId,
                AutomationId = automationId,
                InstaUsernameFrom = recipientUsername,
                MessageSent = message,
                IsSuccess = isSuccess,
                ErrorMessage = errorMessage,
                RetryCount = 0,
                SentAt = DateTime.UtcNow
            };

            var created = await _dmLogRepository.CreateAsync(dmLog);
            _logger.LogInformation($"DM logged: {created.Id} for user {userId}");

            return _mapper.Map<DmLogDto>(created);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error logging DM: {ex.Message}");
            throw;
        }
    }

    public async Task<IEnumerable<DmLogDto>> GetLogsAsync(Guid userId, int pageNumber, int pageSize)
    {
        var logs = await _dmLogRepository.GetByUserAsync(userId, pageNumber, pageSize);
        return _mapper.Map<IEnumerable<DmLogDto>>(logs);
    }

    public async Task<IEnumerable<DmLogDto>> GetAutomationLogsAsync(Guid automationId, int pageNumber, int pageSize)
    {
        var logs = await _dmLogRepository.GetByAutomationAsync(automationId, pageNumber, pageSize);
        return _mapper.Map<IEnumerable<DmLogDto>>(logs);
    }
}
