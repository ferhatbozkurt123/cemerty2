using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CemeteryManagementAPI.Models;

[Table("Sales")]
public class Sale
{
    [Key]
    [Column("SaleID")]
    public int SaleID { get; set; }

    [Required]
    [Column("PlotID")]
    [ForeignKey("Plot")]
    public int PlotID { get; set; }

    [Required]
    [Column("BuyerID")]
    [ForeignKey("Buyer")]
    public int BuyerID { get; set; }

    [Required]
    [Column("SaleDate")]
    public DateTime SaleDate { get; set; } = DateTime.UtcNow;

    [Required]
    [Column("Amount", TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Column("ContractPath", TypeName = "NVARCHAR(MAX)")]
    public string? ContractPath { get; set; }

    // Navigation properties
    [ForeignKey("PlotID")]
    public virtual Plot Plot { get; set; } = null!;

    [ForeignKey("BuyerID")]
    public virtual User Buyer { get; set; } = null!;
}

