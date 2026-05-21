namespace TriggerDM.Core.DTOs;

public class DmLogDto
{
    public Guid Id { get; set; }
    public string InstaUsernameFrom { get; set; }
    public string MessageSent { get; set; }
    public bool IsSuccess { get; set; }
    public string ErrorMessage { get; set; }
    public string AutomationName { get; set; }
    public DateTime SentAt { get; set; }
}

public class DmLogsFilterRequest
{
    public Guid? AutomationId { get; set; }
    public bool? IsSuccess { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
