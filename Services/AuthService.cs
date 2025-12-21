using CemeteryManagementAPI.Data;
using CemeteryManagementAPI.DTOs;
using CemeteryManagementAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace CemeteryManagementAPI.Services;

public interface IAuthService
{
    Task<AuthResponse?> RegisterAsync(RegisterRequest request, int currentUserId);
    Task<AuthResponse?> LoginAsync(LoginRequest request);
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
}

public class AuthService : IAuthService
{
    private readonly CemeteryDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        CemeteryDbContext context,
        IConfiguration configuration,
        ILogger<AuthService> logger)
    {
        _context = context;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request, int currentUserId)
    {
        // Check if current user is admin
        var currentUser = await _context.Users.FindAsync(currentUserId);
        if (currentUser == null || currentUser.UserRole != UserRole.Admin)
        {
            _logger.LogWarning("Non-admin user attempted to register new user");
            return null;
        }

        // Check if email or TCKN already exists
        if (await _context.Users.AnyAsync(u => u.Email == request.Email || u.TCKN == request.TCKN))
        {
            _logger.LogWarning("User registration failed: Email or TCKN already exists");
            return null;
        }

        var user = new User
        {
            TCKN = request.TCKN,
            FullName = request.FullName,
            Email = request.Email,
            PasswordHash = HashPassword(request.Password),
            UserRole = request.UserRole,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var token = GenerateToken(user);
        return new AuthResponse
        {
            Token = token,
            UserID = user.UserID,
            Email = user.Email,
            FullName = user.FullName,
            UserRole = user.UserRole
        };
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
        {
            _logger.LogWarning("Login failed for email: {Email}", request.Email);
            return null;
        }

        var token = GenerateToken(user);
        return new AuthResponse
        {
            Token = token,
            UserID = user.UserID,
            Email = user.Email,
            FullName = user.FullName,
            UserRole = user.UserRole
        };
    }

    public string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
    }

    public bool VerifyPassword(string password, string hash)
    {
        var passwordHash = HashPassword(password);
        return passwordHash == hash;
    }

    private string GenerateToken(User user)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"] ?? "YourSuperSecretKeyForJWTTokenGenerationThatShouldBeAtLeast32Characters";
        var issuer = jwtSettings["Issuer"] ?? "CemeteryManagementAPI";
        var audience = jwtSettings["Audience"] ?? "CemeteryManagementAPI";
        var expirationMinutes = int.Parse(jwtSettings["ExpirationMinutes"] ?? "60");

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, user.UserRole.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

