using CemeteryManagementAPI.Models;

namespace CemeteryManagementAPI.DTOs;

public class InventoryReportResponse
{
    public int TotalPlots { get; set; }
    public int AvailablePlots { get; set; }
    public int OccupiedPlots { get; set; }
    public int SoldPlots { get; set; }
    public int ReservedPlots { get; set; }
    public Dictionary<PlotType, int> PlotsByType { get; set; } = new();
    public Dictionary<PlotStatus, int> PlotsByStatus { get; set; } = new();
}

public class BurialsYearlyReportResponse
{
    public int Year { get; set; }
    public int TotalBurials { get; set; }
    public List<MonthlyBurialCount> MonthlyCounts { get; set; } = new();
}

public class MonthlyBurialCount
{
    public int Month { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class MaintenanceReportResponse
{
    public int TotalTasks { get; set; }
    public int PendingTasks { get; set; }
    public int StartedTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int CancelledTasks { get; set; }
    public Dictionary<ServiceType, int> TasksByServiceType { get; set; } = new();
    public double AverageCompletionDays { get; set; }
    public List<TaskCompletionStats> CompletionStats { get; set; } = new();
}

public class TaskCompletionStats
{
    public ServiceType ServiceType { get; set; }
    public int CompletedCount { get; set; }
    public double AverageDays { get; set; }
}

