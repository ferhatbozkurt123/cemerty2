using CemeteryManagementAPI.Models;
using System.ComponentModel.DataAnnotations;

namespace CemeteryManagementAPI.DTOs;

public class PlotResponse
{
    public int PlotID { get; set; }
    public string BlockNumber { get; set; } = string.Empty;
    public string ParcelNumber { get; set; } = string.Empty;
    public PlotType PlotType { get; set; }
    public PlotStatus Status { get; set; }
    public int Capacity { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PlotCreateRequest
{
    [Required]
    [StringLength(50)]
    public string BlockNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string ParcelNumber { get; set; } = string.Empty;

    [Required]
    public PlotType PlotType { get; set; }

    [Required]
    public PlotStatus Status { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }

    [Required]
    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }
}

public class PlotUpdateRequest
{
    [StringLength(50)]
    public string? BlockNumber { get; set; }

    [StringLength(50)]
    public string? ParcelNumber { get; set; }

    public PlotType? PlotType { get; set; }

    public PlotStatus? Status { get; set; }

    [Range(1, int.MaxValue)]
    public int? Capacity { get; set; }

    [Range(0, double.MaxValue)]
    public decimal? Price { get; set; }
}

public class PlotSearchRequest
{
    public string? Block { get; set; }
    public string? Parcel { get; set; }
}

