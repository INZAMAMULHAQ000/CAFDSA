using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models.DTOs;

/// <summary>
/// DTO for creating a Person with multiple roles, role-specific details, and optional login.
/// </summary>
public class CreatePersonDto
{
    // ====================================================
    // COMMON PERSON FIELDS
    // ====================================================
    
    [Required(ErrorMessage = "Name is required")]
    [StringLength(150, ErrorMessage = "Name cannot exceed 150 characters")]
    public string Name { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters")]
    public string? Email { get; set; }

    [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters")]
    public string? Phone { get; set; }

    [StringLength(50, ErrorMessage = "Emirate cannot exceed 50 characters")]
    public string? Emirate { get; set; }

    [StringLength(250, ErrorMessage = "Address cannot exceed 250 characters")]
    public string? Address { get; set; }

    // ====================================================
    // ROLES
    // ====================================================
    
    [Required(ErrorMessage = "At least one role is required")]
    [MinLength(1, ErrorMessage = "At least one role must be selected")]
    public List<string> Roles { get; set; } = new List<string>();

    // ====================================================
    // EMPLOYEE ROLE DETAILS (Optional)
    // ====================================================
    
    public int? EmployeeRoleId { get; set; }
    
    public int? TradeId { get; set; }
    
    public DateTime? JoinDate { get; set; }

    // ====================================================
    // CUSTOMER ROLE DETAILS (Optional)
    // ====================================================
    
    [StringLength(150, ErrorMessage = "Company name cannot exceed 150 characters")]
    public string? CompanyName { get; set; }
    
    [StringLength(250, ErrorMessage = "Billing address cannot exceed 250 characters")]
    public string? BillingAddress { get; set; }

    // ====================================================
    // VENDOR ROLE DETAILS (Optional)
    // ====================================================
    
    [StringLength(150, ErrorMessage = "Vendor company name cannot exceed 150 characters")]
    public string? VendorCompanyName { get; set; }
    
    [StringLength(100, ErrorMessage = "Trade license number cannot exceed 100 characters")]
    public string? TradeLicenseNo { get; set; }
    
    [StringLength(100, ErrorMessage = "Service category cannot exceed 100 characters")]
    public string? ServiceCategory { get; set; }

    // ====================================================
    // LOGIN (Optional)
    // ====================================================
    
    public bool EnableLogin { get; set; } = false;
    
    [StringLength(100, ErrorMessage = "Username cannot exceed 100 characters")]
    public string? Username { get; set; }
    
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters")]
    public string? Password { get; set; }
}
