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
public class PlotsController : ControllerBase
{
    private readonly CemeteryDbContext _context;
    private readonly ILogger<PlotsController> _logger;

    public PlotsController(CemeteryDbContext context, ILogger<PlotsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PlotResponse>>> GetPlots()
    {
        var plots = await _context.Plots
            .Select(p => new PlotResponse
            {
                PlotID = p.PlotID,
                BlockNumber = p.BlockNumber,
                ParcelNumber = p.ParcelNumber,
                PlotType = p.PlotType,
                Status = p.Status,
                Capacity = p.Capacity,
                Price = p.Price,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync();

        return Ok(plots);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PlotResponse>> GetPlot(int id)
    {
        var plot = await _context.Plots
            .Where(p => p.PlotID == id)
            .Select(p => new PlotResponse
            {
                PlotID = p.PlotID,
                BlockNumber = p.BlockNumber,
                ParcelNumber = p.ParcelNumber,
                PlotType = p.PlotType,
                Status = p.Status,
                Capacity = p.Capacity,
                Price = p.Price,
                CreatedAt = p.CreatedAt
            })
            .FirstOrDefaultAsync();

        if (plot == null)
        {
            return NotFound(new { message = $"Plot with ID {id} not found." });
        }

        return Ok(plot);
    }

    [HttpGet("available")]
    public async Task<ActionResult<IEnumerable<PlotResponse>>> GetAvailablePlots()
    {
        var plots = await _context.Plots
            .Where(p => p.Status == PlotStatus.Available || p.Status == PlotStatus.Reserved)
            .Select(p => new PlotResponse
            {
                PlotID = p.PlotID,
                BlockNumber = p.BlockNumber,
                ParcelNumber = p.ParcelNumber,
                PlotType = p.PlotType,
                Status = p.Status,
                Capacity = p.Capacity,
                Price = p.Price,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync();

        return Ok(plots);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<PlotResponse>>> SearchPlots([FromQuery] PlotSearchRequest request)
    {
        var query = _context.Plots.AsQueryable();

        if (!string.IsNullOrEmpty(request.Block))
        {
            query = query.Where(p => p.BlockNumber.Contains(request.Block));
        }

        if (!string.IsNullOrEmpty(request.Parcel))
        {
            query = query.Where(p => p.ParcelNumber.Contains(request.Parcel));
        }

        var plots = await query
            .Select(p => new PlotResponse
            {
                PlotID = p.PlotID,
                BlockNumber = p.BlockNumber,
                ParcelNumber = p.ParcelNumber,
                PlotType = p.PlotType,
                Status = p.Status,
                Capacity = p.Capacity,
                Price = p.Price,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync();

        return Ok(plots);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PlotResponse>> CreatePlot([FromBody] PlotCreateRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Check if BlockNumber + ParcelNumber combination already exists
        var existingPlot = await _context.Plots
            .FirstOrDefaultAsync(p => p.BlockNumber == request.BlockNumber && p.ParcelNumber == request.ParcelNumber);
        
        if (existingPlot != null)
        {
            return BadRequest(new { message = "A plot with this BlockNumber and ParcelNumber combination already exists." });
        }

        // Validate capacity based on plot type
        if (request.PlotType == PlotType.Single && request.Capacity != 1)
        {
            return BadRequest(new { message = "Single plot type must have capacity of 1." });
        }

        if (request.PlotType == PlotType.Family && request.Capacity < 2)
        {
            return BadRequest(new { message = "Family plot type must have capacity of at least 2." });
        }

        if (request.PlotType == PlotType.MultiCapacity && request.Capacity < 3)
        {
            return BadRequest(new { message = "Multi-Capacity plot type must have capacity of at least 3." });
        }

        // Validate price
        if (request.Price < 0)
        {
            return BadRequest(new { message = "Price cannot be negative." });
        }

        var plot = new Plot
        {
            BlockNumber = request.BlockNumber,
            ParcelNumber = request.ParcelNumber,
            PlotType = request.PlotType,
            Status = request.Status,
            Capacity = request.Capacity,
            Price = request.Price,
            CreatedAt = DateTime.UtcNow
        };

        _context.Plots.Add(plot);
        await _context.SaveChangesAsync();

        var response = new PlotResponse
        {
            PlotID = plot.PlotID,
            BlockNumber = plot.BlockNumber,
            ParcelNumber = plot.ParcelNumber,
            PlotType = plot.PlotType,
            Status = plot.Status,
            Capacity = plot.Capacity,
            Price = plot.Price,
            CreatedAt = plot.CreatedAt
        };

        return CreatedAtAction(nameof(GetPlot), new { id = plot.PlotID }, response);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PlotResponse>> UpdatePlot(int id, [FromBody] PlotUpdateRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var plot = await _context.Plots.FindAsync(id);
        if (plot == null)
        {
            return NotFound(new { message = $"Plot with ID {id} not found." });
        }

        // Check if BlockNumber + ParcelNumber combination already exists (if being changed)
        if ((request.BlockNumber != null || request.ParcelNumber != null))
        {
            var newBlockNumber = request.BlockNumber ?? plot.BlockNumber;
            var newParcelNumber = request.ParcelNumber ?? plot.ParcelNumber;
            
            var existingPlot = await _context.Plots
                .FirstOrDefaultAsync(p => p.BlockNumber == newBlockNumber && 
                                         p.ParcelNumber == newParcelNumber && 
                                         p.PlotID != id);
            
            if (existingPlot != null)
            {
                return BadRequest(new { message = "A plot with this BlockNumber and ParcelNumber combination already exists." });
            }
        }

        // Validate capacity based on plot type
        var plotType = request.PlotType ?? plot.PlotType;
        var capacity = request.Capacity ?? plot.Capacity;

        if (plotType == PlotType.Single && capacity != 1)
        {
            return BadRequest(new { message = "Single plot type must have capacity of 1." });
        }

        if (plotType == PlotType.Family && capacity < 2)
        {
            return BadRequest(new { message = "Family plot type must have capacity of at least 2." });
        }

        if (plotType == PlotType.MultiCapacity && capacity < 3)
        {
            return BadRequest(new { message = "Multi-Capacity plot type must have capacity of at least 3." });
        }

        // Validate price
        if (request.Price.HasValue && request.Price.Value < 0)
        {
            return BadRequest(new { message = "Price cannot be negative." });
        }

        // Prevent changing status if plot has burials or is sold
        if (request.Status.HasValue && request.Status.Value != plot.Status)
        {
            if (plot.Status == PlotStatus.Sold)
            {
                var sale = await _context.Sales.FirstOrDefaultAsync(s => s.PlotID == id);
                if (sale != null)
                {
                    return BadRequest(new { message = "Cannot change status of a sold plot." });
                }
            }

            if (plot.Status == PlotStatus.Occupied && request.Status.Value == PlotStatus.Available)
            {
                var burials = await _context.Burials.CountAsync(b => b.PlotID == id);
                if (burials > 0)
                {
                    return BadRequest(new { message = "Cannot set plot to Available when it has burials." });
                }
            }
        }

        if (request.BlockNumber != null) plot.BlockNumber = request.BlockNumber;
        if (request.ParcelNumber != null) plot.ParcelNumber = request.ParcelNumber;
        if (request.PlotType.HasValue) plot.PlotType = request.PlotType.Value;
        if (request.Status.HasValue) plot.Status = request.Status.Value;
        if (request.Capacity.HasValue) plot.Capacity = request.Capacity.Value;
        if (request.Price.HasValue) plot.Price = request.Price.Value;

        await _context.SaveChangesAsync();

        var response = new PlotResponse
        {
            PlotID = plot.PlotID,
            BlockNumber = plot.BlockNumber,
            ParcelNumber = plot.ParcelNumber,
            PlotType = plot.PlotType,
            Status = plot.Status,
            Capacity = plot.Capacity,
            Price = plot.Price,
            CreatedAt = plot.CreatedAt
        };

        return Ok(response);
    }
}

