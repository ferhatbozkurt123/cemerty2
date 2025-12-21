using CemeteryManagementAPI.Models;
using System.ComponentModel.DataAnnotations;

namespace CemeteryManagementAPI.DTOs;

public class UserResponse
{
    public int UserID { get; set; }
    public string TCKN { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRole UserRole { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserUpdateRequest
{
    [StringLength(100)]
    public string? FullName { get; set; }

    [EmailAddress]
    [StringLength(100)]
    public string? Email { get; set; }

    public UserRole? UserRole { get; set; }
}

public class UserCreateRequest
{
    [Required]
    [StringLength(11, MinimumLength = 11)]
    public string TCKN { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public UserRole UserRole { get; set; }
}

