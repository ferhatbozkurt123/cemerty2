using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CemeteryManagementAPI.Models;

[Table("MaintenanceTasks")]
public class MaintenanceTask
{
    [Key]
    [Column("TaskID")]
    public int TaskID { get; set; }

    [Required]
    [Column("PlotID")]
    [ForeignKey("Plot")]
    public int PlotID { get; set; }

    [Required]
    [Column("RequesterID")]
    [ForeignKey("Requester")]
    public int RequesterID { get; set; }

    [Column("AssignedPersonnelID")]
    [ForeignKey("AssignedPersonnel")]
    public int? AssignedPersonnelID { get; set; }

    [Required]
    [Column("ServiceType")]
    public ServiceType ServiceType { get; set; }

    [Required]
    [Column("Status")]
    public TaskStatus Status { get; set; }

    [Column("Description", TypeName = "NVARCHAR(MAX)")]
    public string? Description { get; set; }

    [Required]
    [Column("RequestDate")]
    public DateTime RequestDate { get; set; } = DateTime.UtcNow;

    [Column("CompletionDate")]
    public DateTime? CompletionDate { get; set; }

    [Required]
    [Column("IsSubscription")]
    public bool IsSubscription { get; set; } = false;

    // Navigation properties
    [ForeignKey("PlotID")]
    public virtual Plot Plot { get; set; } = null!;

    [ForeignKey("RequesterID")]
    public virtual User Requester { get; set; } = null!;

    [ForeignKey("AssignedPersonnelID")]
    public virtual User? AssignedPersonnel { get; set; }
}

