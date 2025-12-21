using System.ComponentModel.DataAnnotations;

namespace CemeteryManagementAPI.DTOs;

public class BurialResponse
{
    public int BurialID { get; set; }
    public int PlotID { get; set; }
    public string TCKN { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public DateTime DateOfDeath { get; set; }
    public DateTime BurialDate { get; set; }
    public string? DocumentPath { get; set; }
    public int? NextOfKinID { get; set; }
    public string? NextOfKinName { get; set; }
}

public class BurialCreateRequest
{
    [Required]
    public int PlotID { get; set; }

    [Required]
    [StringLength(11, MinimumLength = 11)]
    public string TCKN { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public DateTime DateOfBirth { get; set; }

    [Required]
    public DateTime DateOfDeath { get; set; }

    public DateTime? BurialDate { get; set; }

    public int? NextOfKinID { get; set; }
}

public class BurialDocumentUploadRequest
{
    [Required]
    public IFormFile Document { get; set; } = null!;
}

public class BurialUpdateRequest
{
    public int? PlotID { get; set; }
    
    [StringLength(11, MinimumLength = 11)]
    public string? TCKN { get; set; }

    [StringLength(100)]
    public string? FullName { get; set; }

    public DateTime? DateOfBirth { get; set; }

    public DateTime? DateOfDeath { get; set; }

    public DateTime? BurialDate { get; set; }

    public int? NextOfKinID { get; set; }
}

public class BurialSearchRequest
{
    public string? TCKN { get; set; }
    public string? Name { get; set; }
    public int? PlotID { get; set; }
}

