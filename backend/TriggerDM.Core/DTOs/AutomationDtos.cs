namespace TriggerDM.Core.DTOs;

public class AutomationDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string AutoReplyMessage { get; set; }
    public string OptionalLink { get; set; }
    public bool IsActive { get; set; }
    public int TriggerCount { get; set; }
    public int SuccessCount { get; set; }
    public int FailureCount { get; set; }
    public double SuccessRate { get; set; }
    public List<string> Keywords { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateAutomationRequest
{
    public Guid InstagramAccountId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string AutoReplyMessage { get; set; }
    public string OptionalLink { get; set; }
    public List<string> Keywords { get; set; } = new();
    public bool UseAIOptimization { get; set; }
}

public class UpdateAutomationRequest
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string AutoReplyMessage { get; set; }
    public string OptionalLink { get; set; }
    public List<string> Keywords { get; set; } = new();
    public bool IsActive { get; set; }
}
