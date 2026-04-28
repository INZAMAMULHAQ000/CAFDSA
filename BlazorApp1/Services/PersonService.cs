using BlazorApp1.Data;
using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Services;

/// <summary>
/// Service for managing People and their roles in the system.
/// </summary>
public class PersonService
{
    private readonly CafmDbContext _context;

    public PersonService(CafmDbContext context)
    {
        _context = context;
    }

    #region Person CRUD Operations

    /// <summary>
    /// Get all active people with their roles.
    /// </summary>
    public async Task<List<Person>> GetAllPeopleAsync()
    {
        return await _context.People
            .Include(p => p.PersonRoles)
            .Include(p => p.EmployeeDetails)
                .ThenInclude(ed => ed!.EmployeeRole)
            .Include(p => p.EmployeeDetails)
                .ThenInclude(ed => ed!.Trade)
            .Include(p => p.CustomerDetails)
            .Include(p => p.VendorDetails)
            .Include(p => p.UserAccount)
            .Where(p => p.Status)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    /// <summary>
    /// Get a person by ID with all related data.
    /// </summary>
    public async Task<Person?> GetPersonByIdAsync(int personId)
    {
        return await _context.People
            .Include(p => p.PersonRoles)
            .Include(p => p.EmployeeDetails)
                .ThenInclude(ed => ed!.EmployeeRole)
            .Include(p => p.EmployeeDetails)
                .ThenInclude(ed => ed!.Trade)
            .Include(p => p.CustomerDetails)
            .Include(p => p.VendorDetails)
            .Include(p => p.UserAccount)
            .FirstOrDefaultAsync(p => p.PersonId == personId);
    }

    /// <summary>
    /// Get a person by PersonCode.
    /// </summary>
    public async Task<Person?> GetPersonByCodeAsync(string personCode)
    {
        return await _context.People
            .Include(p => p.PersonRoles)
            .Include(p => p.EmployeeDetails)
            .Include(p => p.CustomerDetails)
            .Include(p => p.VendorDetails)
            .Include(p => p.UserAccount)
            .FirstOrDefaultAsync(p => p.PersonCode == personCode);
    }

    /// <summary>
    /// Create a new person.
    /// </summary>
    public async Task<Person> CreatePersonAsync(Person person)
    {
        // Generate PersonCode if not provided
        if (string.IsNullOrEmpty(person.PersonCode))
        {
            person.PersonCode = await GeneratePersonCodeAsync();
        }

        _context.People.Add(person);
        await _context.SaveChangesAsync();
        return person;
    }

    /// <summary>
    /// Update an existing person.
    /// </summary>
    public async Task<Person> UpdatePersonAsync(Person person)
    {
        _context.People.Update(person);
        await _context.SaveChangesAsync();
        return person;
    }

    /// <summary>
    /// Soft delete a person (set Status = false).
    /// </summary>
    public async Task<bool> DeletePersonAsync(int personId)
    {
        var person = await _context.People.FindAsync(personId);
        if (person == null) return false;

        person.Status = false;
        await _context.SaveChangesAsync();
        return true;
    }

    #endregion

    #region Role Management

    /// <summary>
    /// Add a role to a person.
    /// </summary>
    public async Task<bool> AddRoleToPersonAsync(int personId, string roleType)
    {
        // Validate role type
        if (!IsValidRoleType(roleType))
            throw new ArgumentException($"Invalid role type: {roleType}");

        // Check if role already exists
        var existingRole = await _context.PersonRoles
            .FirstOrDefaultAsync(pr => pr.PersonId == personId && pr.RoleType == roleType);

        if (existingRole != null)
            return false; // Role already exists

        var personRole = new PersonRole
        {
            PersonId = personId,
            RoleType = roleType
        };

        _context.PersonRoles.Add(personRole);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Remove a role from a person.
    /// </summary>
    public async Task<bool> RemoveRoleFromPersonAsync(int personId, string roleType)
    {
        var personRole = await _context.PersonRoles
            .FirstOrDefaultAsync(pr => pr.PersonId == personId && pr.RoleType == roleType);

        if (personRole == null)
            return false;

        _context.PersonRoles.Remove(personRole);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Get all people with a specific role.
    /// </summary>
    public async Task<List<Person>> GetPeopleByRoleAsync(string roleType)
    {
        return await _context.People
            .Include(p => p.PersonRoles)
            .Where(p => p.Status && p.PersonRoles.Any(pr => pr.RoleType == roleType))
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    /// <summary>
    /// Check if a person has a specific role.
    /// </summary>
    public async Task<bool> HasRoleAsync(int personId, string roleType)
    {
        return await _context.PersonRoles
            .AnyAsync(pr => pr.PersonId == personId && pr.RoleType == roleType);
    }

    #endregion

    #region Employee Management

    /// <summary>
    /// Create employee details for a person.
    /// </summary>
    public async Task<EmployeeDetails> CreateEmployeeDetailsAsync(EmployeeDetails employeeDetails)
    {
        // Generate EmployeeCode if not provided
        if (string.IsNullOrEmpty(employeeDetails.EmployeeCode))
        {
            employeeDetails.EmployeeCode = await GenerateEmployeeCodeAsync();
        }

        // Ensure Employee role is assigned
        await AddRoleToPersonAsync(employeeDetails.PersonId, "Employee");

        _context.EmployeeDetails.Add(employeeDetails);
        await _context.SaveChangesAsync();
        return employeeDetails;
    }

    /// <summary>
    /// Get all employees.
    /// </summary>
    public async Task<List<EmployeeDetails>> GetAllEmployeesAsync()
    {
        return await _context.EmployeeDetails
            .Include(ed => ed.Person)
            .Include(ed => ed.EmployeeRole)
            .Include(ed => ed.Trade)
            .Where(ed => ed.Person.Status)
            .OrderBy(ed => ed.Person.Name)
            .ToListAsync();
    }

    /// <summary>
    /// Get employees by role.
    /// </summary>
    public async Task<List<EmployeeDetails>> GetEmployeesByRoleAsync(int employeeRoleId)
    {
        return await _context.EmployeeDetails
            .Include(ed => ed.Person)
            .Include(ed => ed.EmployeeRole)
            .Include(ed => ed.Trade)
            .Where(ed => ed.EmployeeRoleId == employeeRoleId && ed.Person.Status)
            .OrderBy(ed => ed.Person.Name)
            .ToListAsync();
    }

    /// <summary>
    /// Get employees by trade.
    /// </summary>
    public async Task<List<EmployeeDetails>> GetEmployeesByTradeAsync(int tradeId)
    {
        return await _context.EmployeeDetails
            .Include(ed => ed.Person)
            .Include(ed => ed.EmployeeRole)
            .Include(ed => ed.Trade)
            .Where(ed => ed.TradeId == tradeId && ed.Person.Status)
            .OrderBy(ed => ed.Person.Name)
            .ToListAsync();
    }

    #endregion

    #region Customer Management

    /// <summary>
    /// Create customer details for a person.
    /// </summary>
    public async Task<CustomerDetails> CreateCustomerDetailsAsync(CustomerDetails customerDetails)
    {
        // Generate CustomerCode if not provided
        if (string.IsNullOrEmpty(customerDetails.CustomerCode))
        {
            customerDetails.CustomerCode = await GenerateCustomerCodeAsync();
        }

        // Ensure Customer role is assigned
        await AddRoleToPersonAsync(customerDetails.PersonId, "Customer");

        _context.CustomerDetails.Add(customerDetails);
        await _context.SaveChangesAsync();
        return customerDetails;
    }

    /// <summary>
    /// Get all customers.
    /// </summary>
    public async Task<List<CustomerDetails>> GetAllCustomersAsync()
    {
        return await _context.CustomerDetails
            .Include(cd => cd.Person)
            .Where(cd => cd.Person.Status)
            .OrderBy(cd => cd.Person.Name)
            .ToListAsync();
    }

    #endregion

    #region Vendor Management

    /// <summary>
    /// Create vendor details for a person.
    /// </summary>
    public async Task<VendorDetails> CreateVendorDetailsAsync(VendorDetails vendorDetails)
    {
        // Generate VendorCode if not provided
        if (string.IsNullOrEmpty(vendorDetails.VendorCode))
        {
            vendorDetails.VendorCode = await GenerateVendorCodeAsync();
        }

        // Ensure Vendor role is assigned
        await AddRoleToPersonAsync(vendorDetails.PersonId, "Vendor");

        _context.VendorDetails.Add(vendorDetails);
        await _context.SaveChangesAsync();
        return vendorDetails;
    }

    /// <summary>
    /// Get all vendors.
    /// </summary>
    public async Task<List<VendorDetails>> GetAllVendorsAsync()
    {
        return await _context.VendorDetails
            .Include(vd => vd.Person)
            .Where(vd => vd.Person.Status)
            .OrderBy(vd => vd.Person.Name)
            .ToListAsync();
    }

    #endregion

    #region Lookup Data

    /// <summary>
    /// Get all employee roles.
    /// </summary>
    public async Task<List<EmployeeRole>> GetEmployeeRolesAsync()
    {
        return await _context.EmployeeRoles
            .OrderBy(er => er.Name)
            .ToListAsync();
    }

    /// <summary>
    /// Get all trades.
    /// </summary>
    public async Task<List<Trade>> GetTradesAsync()
    {
        return await _context.Trades
            .OrderBy(t => t.Name)
            .ToListAsync();
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Generate a unique PersonCode.
    /// </summary>
    private async Task<string> GeneratePersonCodeAsync()
    {
        var lastPerson = await _context.People
            .OrderByDescending(p => p.PersonId)
            .FirstOrDefaultAsync();

        int nextNumber = (lastPerson?.PersonId ?? 0) + 1;
        return $"PPL{nextNumber:D4}";
    }

    /// <summary>
    /// Generate a unique EmployeeCode.
    /// </summary>
    private async Task<string> GenerateEmployeeCodeAsync()
    {
        var lastEmployee = await _context.EmployeeDetails
            .OrderByDescending(e => e.EmployeeId)
            .FirstOrDefaultAsync();

        int nextNumber = (lastEmployee?.EmployeeId ?? 0) + 1;
        return $"EMP{nextNumber:D4}";
    }

    /// <summary>
    /// Generate a unique CustomerCode.
    /// </summary>
    private async Task<string> GenerateCustomerCodeAsync()
    {
        var lastCustomer = await _context.CustomerDetails
            .OrderByDescending(c => c.CustomerId)
            .FirstOrDefaultAsync();

        int nextNumber = (lastCustomer?.CustomerId ?? 0) + 1;
        return $"CUST{nextNumber:D4}";
    }

    /// <summary>
    /// Generate a unique VendorCode.
    /// </summary>
    private async Task<string> GenerateVendorCodeAsync()
    {
        var lastVendor = await _context.VendorDetails
            .OrderByDescending(v => v.VendorId)
            .FirstOrDefaultAsync();

        int nextNumber = (lastVendor?.VendorId ?? 0) + 1;
        return $"VEND{nextNumber:D4}";
    }

    /// <summary>
    /// Validate role type.
    /// </summary>
    private bool IsValidRoleType(string roleType)
    {
        return roleType == "Customer" || roleType == "Employee" || roleType == "Vendor";
    }

    #endregion
}
