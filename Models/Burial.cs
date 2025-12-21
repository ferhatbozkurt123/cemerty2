using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CemeteryManagementAPI.Models;

[Table("Burials")]
public class Burial
{
    [Key]
    [Column("BurialID")]
    public int BurialID { get; set; }

    [Required]
    [Column("PlotID")]
    [ForeignKey("Plot")]
    public int PlotID { get; set; }

    [Required]
    [StringLength(11)]
    [Column("TCKN")]
    public string TCKN { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Column("FullName")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [Column("DateOfBirth", TypeName = "DATE")]
    public DateTime DateOfBirth { get; set; }

    [Required]
    [Column("DateOfDeath", TypeName = "DATE")]
    public DateTime DateOfDeath { get; set; }

    [Required]
    [Column("BurialDate")]
    public DateTime BurialDate { get; set; } = DateTime.UtcNow;

    [Column("DocumentPath", TypeName = "NVARCHAR(MAX)")]
    public string? DocumentPath { get; set; }

    [Column("NextOfKinID")]
    [ForeignKey("NextOfKin")]
    public int? NextOfKinID { get; set; }

    // Navigation properties
    [ForeignKey("PlotID")]
    public virtual Plot Plot { get; set; } = null!;

    [ForeignKey("NextOfKinID")]
    public virtual User? NextOfKin { get; set; }
}

