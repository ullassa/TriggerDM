namespace TriggerDM.Infrastructure.Services;

using AutoMapper;
using Microsoft.Extensions.Logging;
using TriggerDM.Core.DTOs;
using TriggerDM.Core.Entities;
using TriggerDM.Core.Exceptions;
using TriggerDM.Core.Interfaces;

public class AutomationService : IAutomationService
{
    private readonly IAutomationRepository _automationRepository;
    private readonly IUserRepository _userRepository;
    private readonly IDmLogRepository _dmLogRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<AutomationService> _logger;

    public AutomationService(
        IAutomationRepository automationRepository,
        IUserRepository userRepository,
        IDmLogRepository dmLogRepository,
        IMapper mapper,
        ILogger<AutomationService> logger)
    {
        _automationRepository = automationRepository;
        _userRepository = userRepository;
        _dmLogRepository = dmLogRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<AutomationDto> CreateAsync(Guid userId, CreateAutomationRequest request)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new NotFoundException("User", userId.ToString());
            }

            var automation = new Automation
            {
                UserId = userId,
                InstagramAccountId = request.InstagramAccountId,
                Name = request.Name,
                Description = request.Description,
                AutoReplyMessage = request.AutoReplyMessage,
                OptionalLink = request.OptionalLink,
                UseAIOptimization = request.UseAIOptimization,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var createdAutomation = await _automationRepository.CreateAsync(automation);

            // Add keywords
            if (request.Keywords.Any())
            {
                foreach (var keyword in request.Keywords)
                {
                    var automationKeyword = new AutomationKeyword
                    {
                        AutomationId = createdAutomation.Id,
                        Keyword = keyword.ToLower(),
                        CaseSensitive = false,
                        CreatedAt = DateTime.UtcNow
                    };
                    // Save keywords (would need bulk operation in real scenario)
                }
            }

            _logger.LogInformation($"Automation created: {createdAutomation.Id} for user {userId}");

            return _mapper.Map<AutomationDto>(createdAutomation);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating automation: {ex.Message}");
            throw;
        }
    }

    public async Task<AutomationDto> GetByIdAsync(Guid id, Guid userId)
    {
        var automation = await _automationRepository.GetByIdAsync(id);
        if (automation == null || automation.UserId != userId)
        {
            throw new NotFoundException("Automation", id.ToString());
        }

        return _mapper.Map<AutomationDto>(automation);
    }

    public async Task<IEnumerable<AutomationDto>> GetUserAutomationsAsync(Guid userId)
    {
        var automations = await _automationRepository.GetByUserAsync(userId);
        return _mapper.Map<IEnumerable<AutomationDto>>(automations);
    }

    public async Task<AutomationDto> UpdateAsync(Guid id, Guid userId, UpdateAutomationRequest request)
    {
        var automation = await _automationRepository.GetByIdAsync(id);
        if (automation == null || automation.UserId != userId)
        {
            throw new NotFoundException("Automation", id.ToString());
        }

        automation.Name = request.Name;
        automation.Description = request.Description;
        automation.AutoReplyMessage = request.AutoReplyMessage;
        automation.OptionalLink = request.OptionalLink;
        automation.IsActive = request.IsActive;
        automation.UpdatedAt = DateTime.UtcNow;

        var updated = await _automationRepository.UpdateAsync(automation);
        return _mapper.Map<AutomationDto>(updated);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var automation = await _automationRepository.GetByIdAsync(id);
        if (automation == null || automation.UserId != userId)
        {
            throw new NotFoundException("Automation", id.ToString());
        }

        return await _automationRepository.DeleteAsync(id);
    }

    public async Task<bool> ToggleActiveAsync(Guid id, Guid userId)
    {
        var automation = await _automationRepository.GetByIdAsync(id);
        if (automation == null || automation.UserId != userId)
        {
            throw new NotFoundException("Automation", id.ToString());
        }

        automation.IsActive = !automation.IsActive;
        automation.UpdatedAt = DateTime.UtcNow;
        await _automationRepository.UpdateAsync(automation);

        return automation.IsActive;
    }

    public async Task<DashboardStatsDto> GetDashboardStatsAsync(Guid userId)
    {
        var automations = await _automationRepository.GetByUserAsync(userId);
        var userLogs = await _dmLogRepository.GetByUserAsync(userId, 1, 100);
        var monthlyCount = await _dmLogRepository.GetMonthlyDmCountAsync(userId);

        var stats = new DashboardStatsDto
        {
            TotalDmsSent = userLogs.Count(),
            ActiveAutomations = automations.Count(a => a.IsActive),
            DmsSentThisMonth = monthlyCount,
            DmsLimitThisMonth = 1000, // TODO: Get from subscription
            AverageSuccessRate = CalculateAverageSuccessRate(automations),
            DmsPerDay = CalculateDmsPerDay(userLogs),
            TopAutomations = GetTopAutomations(automations)
        };

        return stats;
    }

    private double CalculateAverageSuccessRate(IEnumerable<Automation> automations)
    {
        if (!automations.Any()) return 0;

        var totalSuccess = 0;
        var totalCount = 0;

        foreach (var automation in automations)
        {
            var total = automation.SuccessCount + automation.FailureCount;
            if (total > 0)
            {
                totalSuccess += automation.SuccessCount;
                totalCount += total;
            }
        }

        return totalCount > 0 ? (double)totalSuccess / totalCount * 100 : 0;
    }

    private List<ChartDataPoint> CalculateDmsPerDay(IEnumerable<DmLog> logs)
    {
        var last7Days = Enumerable.Range(0, 7)
            .Select(i => DateTime.UtcNow.AddDays(-i).Date)
            .OrderBy(d => d)
            .ToList();

        return last7Days.Select(date => new ChartDataPoint
        {
            Label = date.ToString("MMM dd"),
            Value = logs.Where(l => l.SentAt.Date == date).Count()
        }).ToList();
    }

    private List<AutomationPerformance> GetTopAutomations(IEnumerable<Automation> automations)
    {
        return automations
            .OrderByDescending(a => a.SuccessCount)
            .Take(5)
            .Select(a => new AutomationPerformance
            {
                Name = a.Name,
                SuccessCount = a.SuccessCount,
                FailureCount = a.FailureCount,
                SuccessRate = a.TriggerCount > 0 ? (double)a.SuccessCount / a.TriggerCount * 100 : 0
            })
            .ToList();
    }
}
