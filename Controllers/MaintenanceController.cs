using CemeteryManagementAPI.Data;
using CemeteryManagementAPI.DTOs;
using CemeteryManagementAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CemeteryManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MaintenanceController : ControllerBase
{
    private readonly CemeteryDbContext _context;
    private readonly ILogger<MaintenanceController> _logger;

    public MaintenanceController(CemeteryDbContext context, ILogger<MaintenanceController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MaintenanceTaskResponse>>> GetMaintenanceTasks([FromQuery] Models.TaskStatus? status = null)
    {
        var query = _context.MaintenanceTasks
            .Include(m => m.Plot)
            .Include(m => m.Requester)
            .Include(m => m.AssignedPersonnel)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(m => m.Status == status.Value);
        }

        var tasks = await query
            .Select(m => new MaintenanceTaskResponse
            {
                TaskID = m.TaskID,
                PlotID = m.PlotID,
                BlockNumber = m.Plot.BlockNumber,
                ParcelNumber = m.Plot.ParcelNumber,
                RequesterID = m.RequesterID,
                RequesterName = m.Requester.FullName,
                AssignedPersonnelID = m.AssignedPersonnelID,
                AssignedPersonnelName = m.AssignedPersonnel != null ? m.AssignedPersonnel.FullName : null,
                ServiceType = m.ServiceType,
                Status = m.Status,
                RequestDate = m.RequestDate,
                CompletionDate = m.CompletionDate,
                IsSubscription = m.IsSubscription,
                Description = m.Description
            })
            .ToListAsync();

        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MaintenanceTaskResponse>> GetMaintenanceTask(int id)
    {
        var task = await _context.MaintenanceTasks
            .Include(m => m.Plot)
            .Include(m => m.Requester)
            .Include(m => m.AssignedPersonnel)
            .Where(m => m.TaskID == id)
            .Select(m => new MaintenanceTaskResponse
            {
                TaskID = m.TaskID,
                PlotID = m.PlotID,
                BlockNumber = m.Plot.BlockNumber,
                ParcelNumber = m.Plot.ParcelNumber,
                RequesterID = m.RequesterID,
                RequesterName = m.Requester.FullName,
                AssignedPersonnelID = m.AssignedPersonnelID,
                AssignedPersonnelName = m.AssignedPersonnel != null ? m.AssignedPersonnel.FullName : null,
                ServiceType = m.ServiceType,
                Status = m.Status,
                RequestDate = m.RequestDate,
                CompletionDate = m.CompletionDate,
                IsSubscription = m.IsSubscription
            })
            .FirstOrDefaultAsync();

        if (task == null)
        {
            return NotFound(new { message = $"Maintenance task with ID {id} not found." });
        }

        return Ok(task);
    }

    [HttpPost]
    public async Task<ActionResult<MaintenanceTaskResponse>> CreateMaintenanceTask([FromBody] MaintenanceTaskCreateRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Check if plot exists
        var plot = await _context.Plots.FindAsync(request.PlotID);
        if (plot == null)
        {
            return BadRequest(new { message = "Plot not found." });
        }

        // Get current user ID
        var currentUserId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

        var task = new MaintenanceTask
        {
            PlotID = request.PlotID,
            RequesterID = currentUserId,
            ServiceType = request.ServiceType,
            Status = Models.TaskStatus.Pending,
            RequestDate = DateTime.UtcNow,
            IsSubscription = request.IsSubscription,
            Description = request.Description
        };

        _context.MaintenanceTasks.Add(task);
        await _context.SaveChangesAsync();

        var requester = await _context.Users.FindAsync(currentUserId);
        var response = new MaintenanceTaskResponse
        {
            TaskID = task.TaskID,
            PlotID = task.PlotID,
            BlockNumber = plot.BlockNumber,
            ParcelNumber = plot.ParcelNumber,
            RequesterID = task.RequesterID,
            RequesterName = requester!.FullName,
            AssignedPersonnelID = task.AssignedPersonnelID,
            ServiceType = task.ServiceType,
            Status = task.Status,
            RequestDate = task.RequestDate,
            CompletionDate = task.CompletionDate,
            IsSubscription = task.IsSubscription,
            Description = task.Description
        };

        return CreatedAtAction(nameof(GetMaintenanceTask), new { id = task.TaskID }, response);
    }

    [HttpPut("{id}/assign")]
    [Authorize(Roles = "Admin,Personnel")]
    public async Task<ActionResult<MaintenanceTaskResponse>> AssignTask(int id, [FromBody] MaintenanceTaskAssignRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var task = await _context.MaintenanceTasks
            .Include(m => m.Plot)
            .Include(m => m.Requester)
            .FirstOrDefaultAsync(m => m.TaskID == id);

        if (task == null)
        {
            return NotFound(new { message = $"Maintenance task with ID {id} not found." });
        }

        // Check if assigned personnel exists and is Personnel role
        var personnel = await _context.Users.FindAsync(request.AssignedPersonnelID);
        if (personnel == null)
        {
            return BadRequest(new { message = "Personnel not found." });
        }

        if (personnel.UserRole != UserRole.Personnel)
        {
            return BadRequest(new { message = "Assigned user must be Personnel role." });
        }

        task.AssignedPersonnelID = request.AssignedPersonnelID;
        if (task.Status == Models.TaskStatus.Pending)
        {
            task.Status = Models.TaskStatus.Started;
        }

        await _context.SaveChangesAsync();

        var assignedPersonnel = await _context.Users.FindAsync(request.AssignedPersonnelID);
        var response = new MaintenanceTaskResponse
        {
            TaskID = task.TaskID,
            PlotID = task.PlotID,
            BlockNumber = task.Plot.BlockNumber,
            ParcelNumber = task.Plot.ParcelNumber,
            RequesterID = task.RequesterID,
            RequesterName = task.Requester.FullName,
            AssignedPersonnelID = task.AssignedPersonnelID,
            AssignedPersonnelName = assignedPersonnel!.FullName,
            ServiceType = task.ServiceType,
            Status = task.Status,
            RequestDate = task.RequestDate,
            CompletionDate = task.CompletionDate,
            IsSubscription = task.IsSubscription,
            Description = task.Description
        };

        return Ok(response);
    }

    [HttpPut("{id}/status")]
    [Authorize(Roles = "Admin,Personnel")]
    public async Task<ActionResult<MaintenanceTaskResponse>> UpdateTaskStatus(int id, [FromBody] MaintenanceTaskStatusUpdateRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var task = await _context.MaintenanceTasks
            .Include(m => m.Plot)
            .Include(m => m.Requester)
            .Include(m => m.AssignedPersonnel)
            .FirstOrDefaultAsync(m => m.TaskID == id);

        if (task == null)
        {
            return NotFound(new { message = $"Maintenance task with ID {id} not found." });
        }

        task.Status = request.Status;

        if (request.Status == Models.TaskStatus.Completed)
        {
            task.CompletionDate = DateTime.UtcNow;
        }
        else if (request.Status == Models.TaskStatus.Cancelled)
        {
            task.CompletionDate = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        var response = new MaintenanceTaskResponse
        {
            TaskID = task.TaskID,
            PlotID = task.PlotID,
            BlockNumber = task.Plot.BlockNumber,
            ParcelNumber = task.Plot.ParcelNumber,
            RequesterID = task.RequesterID,
            RequesterName = task.Requester.FullName,
            AssignedPersonnelID = task.AssignedPersonnelID,
            AssignedPersonnelName = task.AssignedPersonnel != null ? task.AssignedPersonnel.FullName : null,
            ServiceType = task.ServiceType,
            Status = task.Status,
            RequestDate = task.RequestDate,
            CompletionDate = task.CompletionDate,
            IsSubscription = task.IsSubscription,
            Description = task.Description
        };

        return Ok(response);
    }
}

