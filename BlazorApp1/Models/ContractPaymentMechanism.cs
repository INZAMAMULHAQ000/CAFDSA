using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("contract_payment_mechanism")]
public class ContractPaymentMechanism
{
    [Key]
    public int Id { get; set; }

    public int ContractId { get; set; }

    [ForeignKey("ContractId")]
    public virtual Contract? Contract { get; set; }

    public int? ServicePaymentId { get; set; }

    [ForeignKey("ServicePaymentId")]
    public virtual ServicePaymentType? ServicePayment { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Percentage { get; set; }

    public bool GeneratePerCalendarSession { get; set; }
    public bool GenerateFailedPeriods { get; set; }

    public bool Response { get; set; }
    public bool Attend { get; set; }
    public bool Contain { get; set; }
    public bool Fix { get; set; }
    public bool UserDefined { get; set; }

    [StringLength(200)]
    public string? CalendarSessionResponseTime { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedDate { get; set; }
}
