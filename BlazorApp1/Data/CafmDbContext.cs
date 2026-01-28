using Microsoft.EntityFrameworkCore;
using BlazorApp1.Models;

namespace BlazorApp1.Data;

public class CafmDbContext : DbContext
{
    public CafmDbContext(DbContextOptions<CafmDbContext> options) : base(options)
    {
    }

    public DbSet<WorkOrder> WorkOrders { get; set; }
    public DbSet<Building> Buildings { get; set; }
    public DbSet<Location> Locations { get; set; }
    public DbSet<Contract> Contracts { get; set; }
    public DbSet<Reporter> Reporters { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed data for initial dropdowns
        modelBuilder.Entity<Building>().HasData(
            new Building { Id = 1, Name = "Main Campus", Code = "MC01", Address = "123 University Ave", Country = "USA", PostCode = "12345" },
            new Building { Id = 2, Name = "Research Lab", Code = "RL02", Address = "456 Science Park", Country = "USA", PostCode = "67890" },
            new Building { Id = 3, Name = "Admin Office", Code = "AO03", Address = "789 Business Rd", Country = "USA", PostCode = "13579" },
            new Building { Id = 4, Name = "Building 4" },
            new Building { Id = 5, Name = "Building 5" },
            new Building { Id = 6, Name = "Building 6" },
            new Building { Id = 7, Name = "Building 7" },
            new Building { Id = 8, Name = "Building 8" },
            new Building { Id = 9, Name = "Building 9" },
            new Building { Id = 10, Name = "Building 10" }
        );

        modelBuilder.Entity<Contract>().HasData(
            Enumerable.Range(1, 10).Select(i => new Contract { Id = i, Name = $"Contract {i}" }).ToArray()
        );

        modelBuilder.Entity<Reporter>().HasData(
            new Reporter { Id = 1, FirstName = "Mohammed", LastName = "Ali", Email = "mohammed@example.com", Telephone = "1234567", BuildingId = 1, StaffId = "S001" },
            new Reporter { Id = 2, FirstName = "Ahmed", LastName = "Khan", Email = "ahmed@example.com", Telephone = "7654321", BuildingId = 2, StaffId = "S002" }
        );
    }
}
