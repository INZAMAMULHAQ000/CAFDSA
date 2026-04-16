using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Data;

/// <summary>
/// Development-only Data Seeder for Buildings and Locations.
/// This utility generates a controlled set of data for hierarchy testing.
/// </summary>
public static class DevDataSeeder
{
    public static void Seed(CafmDbContext context)
    {
        // Development seed data should be additive and idempotent.
        // Avoid deleting seeded buildings/locations because users may have created
        // work orders against them and those records must survive app restarts.
        var dummyBuildingNames = Enumerable.Range(1, 20).Select(i => $"Building {i:D2}").ToList();
        var existingBuildingsByName = context.Buildings
            .Where(b => dummyBuildingNames.Contains(b.Name))
            .ToDictionary(b => b.Name, b => b);

        // 1. Ensure 20 Buildings exist
        var buildings = new List<Building>();
        for (int i = 1; i <= 20; i++)
        {
            var buildingName = $"Building {i:D2}";
            if (existingBuildingsByName.TryGetValue(buildingName, out var existingBuilding))
            {
                buildings.Add(existingBuilding);
                continue;
            }

            var building = new Building
            {
                Name = buildingName,
                BuildingCode = $"B{i:D2}",
                IsActive = true,
                CreatedDate = DateTime.Now
            };
            buildings.Add(building);
            context.Buildings.Add(building);
        }

        context.SaveChanges(); // Persist new buildings to generate IDs if needed

        // 2. Ensure 30 Locations per seeded Building
        foreach (var building in buildings)
        {
            var buildingNum = building.Name.Split(' ').Last();
            var existingLocationNames = context.Locations
                .Where(l => l.BuildingId == building.Id)
                .Select(l => l.Name)
                .ToHashSet();

            for (int j = 1; j <= 30; j++)
            {
                var locationName = $"Location {buildingNum}-{j:D2}";
                if (existingLocationNames.Contains(locationName))
                {
                    continue;
                }

                context.Locations.Add(new Location
                {
                    BuildingId = building.Id,
                    Name = locationName,
                    LocationNo = $"{building.BuildingCode}-L{j:D2}",
                    Description = $"Development seed location {j} for {building.Name}"
                });
            }
        }

        context.SaveChanges();

        // 3. Seed User Accounts
        var adminUser = context.UserAccounts.FirstOrDefault(u => u.LoginName == "admin");
        if (adminUser == null)
        {
            context.UserAccounts.Add(new UserAccount
            {
                LoginName = "admin",
                Password = "password123",
                FullName = "Administrator User",
                Email = "admin@cafm.com",
                AccountProfile = "Admin",
                IntuitiveUserRole = "Admin",
                AccountDisabled = false,
                LockedOut = false,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now
            });
        }
        else
        {
            adminUser.Password = "password123";
            adminUser.AccountDisabled = false;
            adminUser.LockedOut = false;
        }

        SeedResourceUser(context, "resource", "Resource Tech", "tech@cafm.com");
        SeedResourceUser(context, "tech1", "Technician One", "tech1@cafm.com");
        SeedResourceUser(context, "tech2", "Technician Two", "tech2@cafm.com");
        SeedResourceUser(context, "tech3", "Technician Three", "tech3@cafm.com");
        SeedResourceUser(context, "tech4", "Technician Four", "tech4@cafm.com");

        context.SaveChanges();

        // 4. Seed SLA Priority Configurations
        SeedSLAConfigurations(context);
    }

    private static void SeedSLAConfigurations(CafmDbContext context)
    {
        var existingConfigs = context.SLAPriorityConfigs.ToList();
        
        var slaConfigs = new[]
        {
            new { Priority = "P1", RespondMinutes = 5, AttendMinutes = 10, ResolveMinutes = (int?)60 },
            new { Priority = "P2", RespondMinutes = 30, AttendMinutes = 60, ResolveMinutes = (int?)180 },
            new { Priority = "P3", RespondMinutes = 180, AttendMinutes = 360, ResolveMinutes = (int?)1440 },
            new { Priority = "P4", RespondMinutes = 1440, AttendMinutes = 2880, ResolveMinutes = (int?)null }
        };

        foreach (var config in slaConfigs)
        {
            var existing = existingConfigs.FirstOrDefault(c => c.Priority == config.Priority);
            if (existing == null)
            {
                context.SLAPriorityConfigs.Add(new SLAPriorityConfig
                {
                    Priority = config.Priority,
                    RespondMinutes = config.RespondMinutes,
                    AttendMinutes = config.AttendMinutes,
                    ResolveMinutes = config.ResolveMinutes,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                });
            }
            else
            {
                // Update existing config
                existing.RespondMinutes = config.RespondMinutes;
                existing.AttendMinutes = config.AttendMinutes;
                existing.ResolveMinutes = config.ResolveMinutes;
                existing.IsActive = true;
                existing.ModifiedDate = DateTime.Now;
            }
        }

        context.SaveChanges();
    }

    private static void SeedResourceUser(CafmDbContext context, string loginName, string fullName, string email)
    {
        var user = context.UserAccounts.FirstOrDefault(u => u.LoginName == loginName);
        if (user == null)
        {
            context.UserAccounts.Add(new UserAccount
            {
                LoginName = loginName,
                Password = "password123",
                FullName = fullName,
                Email = email,
                AccountProfile = "Resource",
                IntuitiveUserRole = "Resource",
                AccountDisabled = false,
                LockedOut = false,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now
            });

            return;
        }

        user.Password = "password123";
        user.FullName = fullName;
        user.Email = email;
        user.AccountProfile = "Resource";
        user.IntuitiveUserRole = "Resource";
        user.AccountDisabled = false;
        user.LockedOut = false;
        user.ModifiedDate = DateTime.Now;
    }
}


