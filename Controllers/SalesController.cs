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
public class SalesController : ControllerBase
{
    private readonly CemeteryDbContext _context;
    private readonly ILogger<SalesController> _logger;

    public SalesController(CemeteryDbContext context, ILogger<SalesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SaleResponse>>> GetSales()
    {
        var sales = await _context.Sales
            .Include(s => s.Plot)
            .Include(s => s.Buyer)
            .Select(s => new SaleResponse
            {
                SaleID = s.SaleID,
                PlotID = s.PlotID,
                BlockNumber = s.Plot.BlockNumber,
                ParcelNumber = s.Plot.ParcelNumber,
                BuyerID = s.BuyerID,
                BuyerName = s.Buyer.FullName,
                SaleDate = s.SaleDate,
                Amount = s.Amount,
                ContractPath = s.ContractPath
            })
            .ToListAsync();

        return Ok(sales);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SaleResponse>> GetSale(int id)
    {
        var sale = await _context.Sales
            .Include(s => s.Plot)
            .Include(s => s.Buyer)
            .Where(s => s.SaleID == id)
            .Select(s => new SaleResponse
            {
                SaleID = s.SaleID,
                PlotID = s.PlotID,
                BlockNumber = s.Plot.BlockNumber,
                ParcelNumber = s.Plot.ParcelNumber,
                BuyerID = s.BuyerID,
                BuyerName = s.Buyer.FullName,
                SaleDate = s.SaleDate,
                Amount = s.Amount,
                ContractPath = s.ContractPath
            })
            .FirstOrDefaultAsync();

        if (sale == null)
        {
            return NotFound(new { message = $"Sale with ID {id} not found." });
        }

        return Ok(sale);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Personnel")]
    public async Task<ActionResult<SaleResponse>> CreateSale([FromBody] SaleCreateRequest request)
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

        if (plot.Status != PlotStatus.Available && plot.Status != PlotStatus.Reserved)
        {
            return BadRequest(new { message = "Plot is not available for sale." });
        }

        // Validate amount
        if (request.Amount < 0)
        {
            return BadRequest(new { message = "Sale amount cannot be negative." });
        }

        // Check if buyer exists
        var buyer = await _context.Users.FindAsync(request.BuyerID);
        if (buyer == null)
        {
            return BadRequest(new { message = "Buyer not found." });
        }

        // Check if plot is already sold (unique constraint)
        var existingSale = await _context.Sales.FirstOrDefaultAsync(s => s.PlotID == request.PlotID);
        if (existingSale != null)
        {
            return BadRequest(new { message = "This plot has already been sold." });
        }

        var sale = new Sale
        {
            PlotID = request.PlotID,
            BuyerID = request.BuyerID,
            SaleDate = DateTime.UtcNow,
            Amount = request.Amount,
            ContractPath = request.ContractPath
        };

        _context.Sales.Add(sale);

        // Update plot status to Sold
        plot.Status = PlotStatus.Sold;
        _context.Plots.Update(plot);

        await _context.SaveChangesAsync();

        var response = new SaleResponse
        {
            SaleID = sale.SaleID,
            PlotID = sale.PlotID,
            BlockNumber = plot.BlockNumber,
            ParcelNumber = plot.ParcelNumber,
            BuyerID = sale.BuyerID,
            BuyerName = buyer.FullName,
            SaleDate = sale.SaleDate,
            Amount = sale.Amount,
            ContractPath = sale.ContractPath
        };

        return CreatedAtAction(nameof(GetSale), new { id = sale.SaleID }, response);
    }

    [HttpGet("ownership/{plotId}")]
    public async Task<ActionResult<OwnershipResponse>> GetOwnership(int plotId)
    {
        var plot = await _context.Plots.FindAsync(plotId);
        if (plot == null)
        {
            return NotFound(new { message = $"Plot with ID {plotId} not found." });
        }

        var sale = await _context.Sales
            .Include(s => s.Buyer)
            .Where(s => s.PlotID == plotId)
            .OrderByDescending(s => s.SaleDate)
            .FirstOrDefaultAsync();

        var response = new OwnershipResponse
        {
            PlotID = plot.PlotID,
            BlockNumber = plot.BlockNumber,
            ParcelNumber = plot.ParcelNumber,
            OwnerID = sale?.BuyerID,
            OwnerName = sale?.Buyer.FullName,
            OwnerEmail = sale?.Buyer.Email,
            SaleDate = sale?.SaleDate,
            SaleAmount = sale?.Amount
        };

        return Ok(response);
    }
}

