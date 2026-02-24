using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class BuildingOther
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int BuildingId { get; set; }
    
    [ForeignKey("BuildingId")]
    public Building? Building { get; set; }

    // LEASE DETAILS
    public bool? Leasehold { get; set; }
    public string? LeaseType { get; set; }
    public DateTime? LeaseStart { get; set; }
    public DateTime? LeaseFinish { get; set; }
    
    [Column(TypeName = "decimal(18,4)")]
    public decimal? DefServiceChargePerUnit { get; set; }
    public string? PaymentTerms { get; set; }

    // OTHER INFORMATION
    public int? YearBuilt { get; set; }
    public int? Lifespan { get; set; }

    [NotMapped]
    public int? CurrentAge => YearBuilt.HasValue ? DateTime.Now.Year - YearBuilt.Value : null;

    public string? DisposalDetails { get; set; }
    public DateTime? DisposalDate { get; set; }

    public int? ConditionId { get; set; }

    [ForeignKey("ConditionId")]
    public UniversalLookup? Condition { get; set; }

    // FIRE CERTIFICATE
    public string? FireCertificateNumber { get; set; }
    public DateTime? FireCertificateRenewalDate { get; set; }

    // USER DEFINABLE FIELDS
    public string? UserDefined1 { get; set; }
    public string? UserDefined2 { get; set; }
    public string? UserDefined3 { get; set; }
    public string? UserDefined4 { get; set; }
    public string? UserDefined5 { get; set; }

    // PREFERENCES
    public bool AssetClassificationCompulsory { get; set; }
    public int? DefaultContractId { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedDate { get; set; }
}
