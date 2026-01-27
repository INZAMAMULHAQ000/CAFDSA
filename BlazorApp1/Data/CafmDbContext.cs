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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed data for initial dropdowns as requested in idea.md
        modelBuilder.Entity<Building>().HasData(
            Enumerable.Range(1, 17).Select(i => new Building { Id = i, Name = $"Building {i}" }).ToArray()
        );

        modelBuilder.Entity<Contract>().HasData(
            Enumerable.Range(1, 17).Select(i => new Contract { Id = i, Name = $"Contract {i}" }).ToArray()
        );
    }
}
