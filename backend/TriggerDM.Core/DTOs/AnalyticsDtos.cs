namespace TriggerDM.Core.DTOs;

public class DashboardStatsDto
{
    public int TotalDmsSent { get; set; }
    public int ActiveAutomations { get; set; }
    public int ConnectedAccounts { get; set; }
    public double AverageSuccessRate { get; set; }
    public int DmsSentThisMonth { get; set; }
    public int DmsLimitThisMonth { get; set; }
    public List<ChartDataPoint> DmsPerDay { get; set; } = new();
    public List<AutomationPerformance> TopAutomations { get; set; } = new();
}

public class ChartDataPoint
{
    public string Label { get; set; }
    public int Value { get; set; }
}

public class AutomationPerformance
{
    public string Name { get; set; }
    public int SuccessCount { get; set; }
    public int FailureCount { get; set; }
    public double SuccessRate { get; set; }
}
