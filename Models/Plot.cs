using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CemeteryManagementAPI.Models;

[Table("Plots")]
public class Plot
{
    [Key]
    [Column("PlotID")]
    public int PlotID { get; set; }

    [Required]
    [StringLength(50)]
    [Column("BlockNumber")]
    public string BlockNumber { get; set; } = string.Empty; // Ada

    [Required]
    [StringLength(50)]
    [Column("ParcelNumber")]
    public string ParcelNumber { get; set; } = string.Empty; // Parsel

    [Required]
    [Column("PlotType")]
    public PlotType PlotType { get; set; }

    [Required]
    [Column("Status")]
    public PlotStatus Status { get; set; }

    [Required]
    [Column("Capacity")]
    public int Capacity { get; set; }

    [Required]
    [Column("Price", TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Required]
    [Column("CreatedAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
    public virtual ICollection<Burial> Burials { get; set; } = new List<Burial>();
    public virtual ICollection<MaintenanceTask> MaintenanceTasks { get; set; } = new List<MaintenanceTask>();
}

