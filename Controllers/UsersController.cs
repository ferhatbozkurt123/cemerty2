using CemeteryManagementAPI.Data;
using CemeteryManagementAPI.DTOs;
using CemeteryManagementAPI.Models;
using CemeteryManagementAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CemeteryManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly CemeteryDbContext _context;
    private readonly IAuthService _authService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(
        CemeteryDbContext context,
        IAuthService authService,
        ILogger<UsersController> logger)
    {
        _context = context;
        _authService = authService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserResponse>>> GetUsers()
    {
        var users = await _context.Users
            .Select(u => new UserResponse
            {
                UserID = u.UserID,
                TCKN = u.TCKN,
                FullName = u.FullName,
                Email = u.Email,
                UserRole = u.UserRole,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserResponse>> GetUser(int id)
    {
        var user = await _context.Users
            .Where(u => u.UserID == id)
            .Select(u => new UserResponse
            {
                UserID = u.UserID,
                TCKN = u.TCKN,
                FullName = u.FullName,
                Email = u.Email,
                UserRole = u.UserRole,
                CreatedAt = u.CreatedAt
            })
            .FirstOrDefaultAsync();

        if (user == null)
        {
            return NotFound(new { message = $"User with ID {id} not found." });
        }

        return Ok(user);
    }

    [HttpPost]
    public async Task<ActionResult<UserResponse>> CreateUser([FromBody] UserCreateRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Check if email or TCKN already exists
        if (await _context.Users.AnyAsync(u => u.Email == request.Email || u.TCKN == request.TCKN))
        {
            return BadRequest(new { message = "Email or TCKN already exists." });
        }

        var user = new User
        {
            TCKN = request.TCKN,
            FullName = request.FullName,
            Email = request.Email,
            PasswordHash = _authService.HashPassword(request.Password),
            UserRole = request.UserRole,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var response = new UserResponse
        {
            UserID = user.UserID,
            TCKN = user.TCKN,
            FullName = user.FullName,
            Email = user.Email,
            UserRole = user.UserRole,
            CreatedAt = user.CreatedAt
        };

        return CreatedAtAction(nameof(GetUser), new { id = user.UserID }, response);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<UserResponse>> UpdateUser(int id, [FromBody] UserUpdateRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound(new { message = $"User with ID {id} not found." });
        }

        // Check if email is being changed and already exists
        if (!string.IsNullOrEmpty(request.Email) && request.Email != user.Email)
        {
            if (await _context.Users.AnyAsync(u => u.Email == request.Email && u.UserID != id))
            {
                return BadRequest(new { message = "Email already exists." });
            }
            user.Email = request.Email;
        }

        if (!string.IsNullOrEmpty(request.FullName)) user.FullName = request.FullName;
        if (request.UserRole.HasValue) user.UserRole = request.UserRole.Value;

        await _context.SaveChangesAsync();

        var response = new UserResponse
        {
            UserID = user.UserID,
            TCKN = user.TCKN,
            FullName = user.FullName,
            Email = user.Email,
            UserRole = user.UserRole,
            CreatedAt = user.CreatedAt
        };

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUser(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound(new { message = $"User with ID {id} not found." });
        }

        // Prevent deleting yourself
        var currentUserId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        if (user.UserID == currentUserId)
        {
            return BadRequest(new { message = "You cannot delete your own account." });
        }

        // Check if user has related records
        var hasSales = await _context.Sales.AnyAsync(s => s.BuyerID == id);
        var hasBurials = await _context.Burials.AnyAsync(b => b.NextOfKinID == id);
        var hasMaintenanceTasks = await _context.MaintenanceTasks.AnyAsync(m => m.RequesterID == id || m.AssignedPersonnelID == id);

        if (hasSales || hasBurials || hasMaintenanceTasks)
        {
            return BadRequest(new { message = "Cannot delete user with existing related records (sales, burials, or maintenance tasks)." });
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        return Ok(new { message = "User deleted successfully." });
    }
}

