using System.ComponentModel.DataAnnotations;

namespace CemeteryManagementAPI.DTOs;

public class SaleResponse
{
    public int SaleID { get; set; }
    public int PlotID { get; set; }
    public string BlockNumber { get; set; } = string.Empty;
    public string ParcelNumber { get; set; } = string.Empty;
    public int BuyerID { get; set; }
    public string BuyerName { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; }
    public decimal Amount { get; set; }
    public string? ContractPath { get; set; }
}

public class SaleCreateRequest
{
    [Required]
    public int PlotID { get; set; }

    [Required]
    public int BuyerID { get; set; }

    [Required]
    [Range(0, double.MaxValue)]
    public decimal Amount { get; set; }

    public string? ContractPath { get; set; }
}

public class OwnershipResponse
{
    public int PlotID { get; set; }
    public string BlockNumber { get; set; } = string.Empty;
    public string ParcelNumber { get; set; } = string.Empty;
    public int? OwnerID { get; set; }
    public string? OwnerName { get; set; }
    public string? OwnerEmail { get; set; }
    public DateTime? SaleDate { get; set; }
    public decimal? SaleAmount { get; set; }
}

