using CemeteryManagementAPI.Data;
using CemeteryManagementAPI.DTOs;
using CemeteryManagementAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CemeteryManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Personnel")]
public class ReportsController : ControllerBase
{
    private readonly CemeteryDbContext _context;
    private readonly ILogger<ReportsController> _logger;

    public ReportsController(CemeteryDbContext context, ILogger<ReportsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet("inventory")]
    public async Task<ActionResult<InventoryReportResponse>> GetInventoryReport()
    {
        var totalPlots = await _context.Plots.CountAsync();
        var availablePlots = await _context.Plots.CountAsync(p => p.Status == PlotStatus.Available);
        var occupiedPlots = await _context.Plots.CountAsync(p => p.Status == PlotStatus.Occupied);
        var soldPlots = await _context.Plots.CountAsync(p => p.Status == PlotStatus.Sold);
        var reservedPlots = await _context.Plots.CountAsync(p => p.Status == PlotStatus.Reserved);

        var plotsByType = await _context.Plots
            .GroupBy(p => p.PlotType)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Type, x => x.Count);

        var plotsByStatus = await _context.Plots
            .GroupBy(p => p.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count);

        var response = new InventoryReportResponse
        {
            TotalPlots = totalPlots,
            AvailablePlots = availablePlots,
            OccupiedPlots = occupiedPlots,
            SoldPlots = soldPlots,
            ReservedPlots = reservedPlots,
            PlotsByType = plotsByType,
            PlotsByStatus = plotsByStatus
        };

        return Ok(response);
    }

    [HttpGet("burials/yearly")]
    public async Task<ActionResult<BurialsYearlyReportResponse>> GetBurialsYearlyReport([FromQuery] int? year = null)
    {
        var targetYear = year ?? DateTime.UtcNow.Year;

        var totalBurials = await _context.Burials
            .CountAsync(b => b.BurialDate.Year == targetYear);

        var monthlyCounts = await _context.Burials
            .Where(b => b.BurialDate.Year == targetYear)
            .GroupBy(b => b.BurialDate.Month)
            .Select(g => new MonthlyBurialCount
            {
                Month = g.Key,
                MonthName = new DateTime(targetYear, g.Key, 1).ToString("MMMM"),
                Count = g.Count()
            })
            .OrderBy(m => m.Month)
            .ToListAsync();

        // Fill in months with 0 burials
        var allMonths = Enumerable.Range(1, 12).Select(m => new MonthlyBurialCount
        {
            Month = m,
            MonthName = new DateTime(targetYear, m, 1).ToString("MMMM"),
            Count = monthlyCounts.FirstOrDefault(mc => mc.Month == m)?.Count ?? 0
        }).ToList();

        var response = new BurialsYearlyReportResponse
        {
            Year = targetYear,
            TotalBurials = totalBurials,
            MonthlyCounts = allMonths
        };

        return Ok(response);
    }

    [HttpGet("maintenance")]
    public async Task<ActionResult<MaintenanceReportResponse>> GetMaintenanceReport()
    {
        var totalTasks = await _context.MaintenanceTasks.CountAsync();
        var pendingTasks = await _context.MaintenanceTasks.CountAsync(t => t.Status == Models.TaskStatus.Pending);
        var startedTasks = await _context.MaintenanceTasks.CountAsync(t => t.Status == Models.TaskStatus.Started);
        var completedTasks = await _context.MaintenanceTasks.CountAsync(t => t.Status == Models.TaskStatus.Completed);
        var cancelledTasks = await _context.MaintenanceTasks.CountAsync(t => t.Status == Models.TaskStatus.Cancelled);

        var tasksByServiceType = await _context.MaintenanceTasks
            .GroupBy(t => t.ServiceType)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Type, x => x.Count);

        // Calculate average completion days
        var completedTasksWithDates = await _context.MaintenanceTasks
            .Where(t => t.Status == Models.TaskStatus.Completed && t.CompletionDate.HasValue)
            .Select(t => new
            {
                t.ServiceType,
                Days = (t.CompletionDate!.Value - t.RequestDate).TotalDays
            })
            .ToListAsync();

        var averageCompletionDays = completedTasksWithDates.Any()
            ? completedTasksWithDates.Average(t => t.Days)
            : 0;

        // Calculate completion stats by service type
        var completionStats = completedTasksWithDates
            .GroupBy(t => t.ServiceType)
            .Select(g => new TaskCompletionStats
            {
                ServiceType = g.Key,
                CompletedCount = g.Count(),
                AverageDays = g.Average(t => t.Days)
            })
            .ToList();

        var response = new MaintenanceReportResponse
        {
            TotalTasks = totalTasks,
            PendingTasks = pendingTasks,
            StartedTasks = startedTasks,
            CompletedTasks = completedTasks,
            CancelledTasks = cancelledTasks,
            TasksByServiceType = tasksByServiceType,
            AverageCompletionDays = Math.Round(averageCompletionDays, 2),
            CompletionStats = completionStats
        };

        return Ok(response);
    }
}

