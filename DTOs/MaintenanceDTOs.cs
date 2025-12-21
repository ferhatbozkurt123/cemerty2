using CemeteryManagementAPI.Models;
using System.ComponentModel.DataAnnotations;

namespace CemeteryManagementAPI.DTOs;

public class MaintenanceTaskResponse
{
    public int TaskID { get; set; }
    public int PlotID { get; set; }
    public string BlockNumber { get; set; } = string.Empty;
    public string ParcelNumber { get; set; } = string.Empty;
    public int RequesterID { get; set; }
    public string RequesterName { get; set; } = string.Empty;
    public int? AssignedPersonnelID { get; set; }
    public string? AssignedPersonnelName { get; set; }
    public ServiceType ServiceType { get; set; }
    public Models.TaskStatus Status { get; set; }
    public DateTime RequestDate { get; set; }
    public DateTime? CompletionDate { get; set; }
    public bool IsSubscription { get; set; }
    public string? Description { get; set; }
}

public class MaintenanceTaskCreateRequest
{
    [Required]
    public int PlotID { get; set; }

    [Required]
    public ServiceType ServiceType { get; set; }

    public bool IsSubscription { get; set; } = false;

    public string? Description { get; set; }
}

public class MaintenanceTaskAssignRequest
{
    [Required]
    public int AssignedPersonnelID { get; set; }
}

public class MaintenanceTaskStatusUpdateRequest
{
    [Required]
    public Models.TaskStatus Status { get; set; }
}

