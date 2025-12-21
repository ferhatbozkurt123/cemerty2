using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CemeteryManagementAPI.Models;

[Table("Users")]
public class User
{
    [Key]
    [Column("UserID")]
    public int UserID { get; set; }

    [Required]
    [StringLength(11)]
    [Column("TCKN")]
    public string TCKN { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Column("FullName")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [EmailAddress]
    [Column("Email")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Column("PasswordHash", TypeName = "NVARCHAR(MAX)")]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [Column("UserRole")]
    public UserRole UserRole { get; set; }

    [Required]
    [Column("CreatedAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
    public virtual ICollection<Burial> BurialsAsNextOfKin { get; set; } = new List<Burial>();
    public virtual ICollection<MaintenanceTask> MaintenanceTasksAsRequester { get; set; } = new List<MaintenanceTask>();
    public virtual ICollection<MaintenanceTask> MaintenanceTasksAsAssigned { get; set; } = new List<MaintenanceTask>();
}

