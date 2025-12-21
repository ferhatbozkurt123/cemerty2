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
public class BurialsController : ControllerBase
{
    private readonly CemeteryDbContext _context;
    private readonly ILogger<BurialsController> _logger;
    private readonly IWebHostEnvironment _environment;

    public BurialsController(
        CemeteryDbContext context,
        ILogger<BurialsController> logger,
        IWebHostEnvironment environment)
    {
        _context = context;
        _logger = logger;
        _environment = environment;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BurialResponse>>> GetBurials()
    {
        var burials = await _context.Burials
            .Include(b => b.NextOfKin)
            .Select(b => new BurialResponse
            {
                BurialID = b.BurialID,
                PlotID = b.PlotID,
                TCKN = b.TCKN,
                FullName = b.FullName,
                DateOfBirth = b.DateOfBirth,
                DateOfDeath = b.DateOfDeath,
                BurialDate = b.BurialDate,
                DocumentPath = b.DocumentPath,
                NextOfKinID = b.NextOfKinID,
                NextOfKinName = b.NextOfKin != null ? b.NextOfKin.FullName : null
            })
            .ToListAsync();

        return Ok(burials);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BurialResponse>> GetBurial(int id)
    {
        var burial = await _context.Burials
            .Include(b => b.NextOfKin)
            .Where(b => b.BurialID == id)
            .Select(b => new BurialResponse
            {
                BurialID = b.BurialID,
                PlotID = b.PlotID,
                TCKN = b.TCKN,
                FullName = b.FullName,
                DateOfBirth = b.DateOfBirth,
                DateOfDeath = b.DateOfDeath,
                BurialDate = b.BurialDate,
                DocumentPath = b.DocumentPath,
                NextOfKinID = b.NextOfKinID,
                NextOfKinName = b.NextOfKin != null ? b.NextOfKin.FullName : null
            })
            .FirstOrDefaultAsync();

        if (burial == null)
        {
            return NotFound(new { message = $"Burial with ID {id} not found." });
        }

        return Ok(burial);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Personnel")]
    public async Task<ActionResult<BurialResponse>> CreateBurial([FromBody] BurialCreateRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Check if plot exists and is available
        var plot = await _context.Plots.FindAsync(request.PlotID);
        if (plot == null)
        {
            return BadRequest(new { message = "Plot not found." });
        }

        if (plot.Status == PlotStatus.Sold || plot.Status == PlotStatus.Occupied)
        {
            return BadRequest(new { message = "Plot is not available for burial." });
        }

        // Check plot capacity
        var currentBurials = await _context.Burials.CountAsync(b => b.PlotID == request.PlotID);
        if (currentBurials >= plot.Capacity)
        {
            return BadRequest(new { message = $"Plot has reached its capacity of {plot.Capacity}." });
        }

        // Validate dates
        if (request.DateOfBirth >= request.DateOfDeath)
        {
            return BadRequest(new { message = "Date of birth must be before date of death." });
        }

        if (request.DateOfDeath > DateTime.UtcNow)
        {
            return BadRequest(new { message = "Date of death cannot be in the future." });
        }

        // Check if next of kin exists if provided
        if (request.NextOfKinID.HasValue)
        {
            var nextOfKin = await _context.Users.FindAsync(request.NextOfKinID.Value);
            if (nextOfKin == null)
            {
                return BadRequest(new { message = "Next of kin not found." });
            }
        }

        var burial = new Burial
        {
            PlotID = request.PlotID,
            TCKN = request.TCKN,
            FullName = request.FullName,
            DateOfBirth = request.DateOfBirth,
            DateOfDeath = request.DateOfDeath,
            BurialDate = request.BurialDate ?? DateTime.UtcNow,
            NextOfKinID = request.NextOfKinID
        };

        _context.Burials.Add(burial);

        // Update plot status to Occupied
        plot.Status = PlotStatus.Occupied;
        _context.Plots.Update(plot);

        await _context.SaveChangesAsync();

        var response = new BurialResponse
        {
            BurialID = burial.BurialID,
            PlotID = burial.PlotID,
            TCKN = burial.TCKN,
            FullName = burial.FullName,
            DateOfBirth = burial.DateOfBirth,
            DateOfDeath = burial.DateOfDeath,
            BurialDate = burial.BurialDate,
            DocumentPath = burial.DocumentPath,
            NextOfKinID = burial.NextOfKinID
        };

        return CreatedAtAction(nameof(GetBurial), new { id = burial.BurialID }, response);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<BurialResponse>>> SearchBurials([FromQuery] BurialSearchRequest request)
    {
        var query = _context.Burials
            .Include(b => b.NextOfKin)
            .AsQueryable();

        if (!string.IsNullOrEmpty(request.TCKN))
        {
            query = query.Where(b => b.TCKN.Contains(request.TCKN));
        }

        if (!string.IsNullOrEmpty(request.Name))
        {
            query = query.Where(b => b.FullName.Contains(request.Name));
        }

        if (request.PlotID.HasValue)
        {
            query = query.Where(b => b.PlotID == request.PlotID.Value);
        }

        var burials = await query
            .Select(b => new BurialResponse
            {
                BurialID = b.BurialID,
                PlotID = b.PlotID,
                TCKN = b.TCKN,
                FullName = b.FullName,
                DateOfBirth = b.DateOfBirth,
                DateOfDeath = b.DateOfDeath,
                BurialDate = b.BurialDate,
                DocumentPath = b.DocumentPath,
                NextOfKinID = b.NextOfKinID,
                NextOfKinName = b.NextOfKin != null ? b.NextOfKin.FullName : null
            })
            .ToListAsync();

        return Ok(burials);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Personnel")]
    public async Task<ActionResult<BurialResponse>> UpdateBurial(int id, [FromBody] BurialUpdateRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var burial = await _context.Burials.FindAsync(id);
        if (burial == null)
        {
            return NotFound(new { message = $"Burial with ID {id} not found." });
        }

        // If PlotID is being changed, validate new plot
        if (request.PlotID.HasValue && request.PlotID.Value != burial.PlotID)
        {
            var newPlot = await _context.Plots.FindAsync(request.PlotID.Value);
            if (newPlot == null)
            {
                return BadRequest(new { message = "New plot not found." });
            }

            if (newPlot.Status == PlotStatus.Sold || newPlot.Status == PlotStatus.Occupied)
            {
                return BadRequest(new { message = "New plot is not available." });
            }

            // Update old plot status if it becomes empty
            var oldPlot = await _context.Plots.FindAsync(burial.PlotID);
            if (oldPlot != null)
            {
                var otherBurials = await _context.Burials.CountAsync(b => b.PlotID == oldPlot.PlotID && b.BurialID != id);
                if (otherBurials == 0)
                {
                    oldPlot.Status = PlotStatus.Available;
                    _context.Plots.Update(oldPlot);
                }
            }

            burial.PlotID = request.PlotID.Value;
            newPlot.Status = PlotStatus.Occupied;
            _context.Plots.Update(newPlot);
        }

        if (!string.IsNullOrEmpty(request.TCKN)) burial.TCKN = request.TCKN;
        if (!string.IsNullOrEmpty(request.FullName)) burial.FullName = request.FullName;
        if (request.DateOfBirth.HasValue) burial.DateOfBirth = request.DateOfBirth.Value;
        if (request.DateOfDeath.HasValue) burial.DateOfDeath = request.DateOfDeath.Value;
        if (request.BurialDate.HasValue) burial.BurialDate = request.BurialDate.Value;
        if (request.NextOfKinID.HasValue)
        {
            var nextOfKin = await _context.Users.FindAsync(request.NextOfKinID.Value);
            if (nextOfKin == null)
            {
                return BadRequest(new { message = "Next of kin not found." });
            }
            burial.NextOfKinID = request.NextOfKinID.Value;
        }

        await _context.SaveChangesAsync();

        var updatedBurial = await _context.Burials
            .Include(b => b.NextOfKin)
            .Where(b => b.BurialID == id)
            .Select(b => new BurialResponse
            {
                BurialID = b.BurialID,
                PlotID = b.PlotID,
                TCKN = b.TCKN,
                FullName = b.FullName,
                DateOfBirth = b.DateOfBirth,
                DateOfDeath = b.DateOfDeath,
                BurialDate = b.BurialDate,
                DocumentPath = b.DocumentPath,
                NextOfKinID = b.NextOfKinID,
                NextOfKinName = b.NextOfKin != null ? b.NextOfKin.FullName : null
            })
            .FirstOrDefaultAsync();

        return Ok(updatedBurial);
    }

    [HttpPost("{id}/documents")]
    [Authorize(Roles = "Admin,Personnel")]
    public async Task<ActionResult> UploadDocument(int id, [FromForm] BurialDocumentUploadRequest request)
    {
        var burial = await _context.Burials.FindAsync(id);
        if (burial == null)
        {
            return NotFound(new { message = $"Burial with ID {id} not found." });
        }

        if (request.Document == null || request.Document.Length == 0)
        {
            return BadRequest(new { message = "No file uploaded." });
        }

        var uploadsFolder = Path.Combine(_environment.ContentRootPath, "uploads", "burials");
        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        var fileName = $"{burial.BurialID}_{Guid.NewGuid()}{Path.GetExtension(request.Document.FileName)}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await request.Document.CopyToAsync(stream);
        }

        burial.DocumentPath = $"/uploads/burials/{fileName}";
        await _context.SaveChangesAsync();

        return Ok(new { message = "Document uploaded successfully", path = burial.DocumentPath });
    }
}

