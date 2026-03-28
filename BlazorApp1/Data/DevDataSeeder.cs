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
        // 1. Identify and clear old dummy data to ensure repeatability
        // We target buildings with the specific naming convention "Building XX"
        var dummyBuildingNames = Enumerable.Range(1, 20).Select(i => $"Building {i:D2}").ToList();

        var existingDummyBuildings = context.Buildings
            .Where(b => dummyBuildingNames.Contains(b.Name))
            .ToList();

        if (existingDummyBuildings.Any())
        {
            var buildingIds = existingDummyBuildings.Select(b => b.Id).ToList();
            var locationIds = context.Locations
                .Where(l => buildingIds.Contains(l.BuildingId))
                .Select(l => l.Id)
                .ToList();

            // 1. Clear WorkOrders referencing these buildings/locations
            var dummyWorkOrders = context.WorkOrders.Where(wo =>
                (wo.FromBuildingId != null && buildingIds.Contains(wo.FromBuildingId.Value)) ||
                (wo.ToBuildingId != null && buildingIds.Contains(wo.ToBuildingId.Value)) ||
                (wo.FromLocationId != null && locationIds.Contains(wo.FromLocationId.Value)) ||
                (wo.ToLocationId != null && locationIds.Contains(wo.ToLocationId.Value))
            ).ToList();

            if (dummyWorkOrders.Any())
                context.WorkOrders.RemoveRange(dummyWorkOrders);

            // 2. Clear Reporters referencing these buildings/locations
            var dummyReporters = context.Reporters.Where(r =>
                (r.BuildingId != null && buildingIds.Contains(r.BuildingId.Value)) ||
                (r.LocationId != null && locationIds.Contains(r.LocationId.Value))
            ).ToList();

            if (dummyReporters.Any())
                context.Reporters.RemoveRange(dummyReporters);

            // 3. Delete locations first to maintain referential integrity
            var dummyLocations = context.Locations.Where(l => buildingIds.Contains(l.BuildingId)).ToList();
            if (dummyLocations.Any())
            {
                context.Locations.RemoveRange(dummyLocations);
            }

            // 4. Delete buildings (Cascade will handle 1:1 profiles)
            context.Buildings.RemoveRange(existingDummyBuildings);

            context.SaveChanges();
        }

        // 2. Generate 20 Buildings
        var buildings = new List<Building>();
        for (int i = 1; i <= 20; i++)
        {
            var building = new Building
            {
                Name = $"Building {i:D2}",
                Code = $"B{i:D2}",
                IsActive = true,
                CreatedDate = DateTime.Now
            };
            buildings.Add(building);
        }

        context.Buildings.AddRange(buildings);
        context.SaveChanges(); // Persist to database to generate IDs

        // 3. Generate 30 Locations per Building
        var locations = new List<Location>();
        foreach (var building in buildings)
        {
            // Extract the building number for naming the locations (e.g., "01" from "Building 01")
            var buildingNum = building.Name.Split(' ').Last();

            for (int j = 1; j <= 30; j++)
            {
                locations.Add(new Location
                {
                    BuildingId = building.Id,
                    Name = $"Location {buildingNum}-{j:D2}",
                    LocationNo = $"{building.Code}-L{j:D2}",
                    Description = $"Development seed location {j} for {building.Name}"
                });
            }
        }

        context.Locations.AddRange(locations);
        context.SaveChanges();

        // 4. Seed User Accounts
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

        var resUser = context.UserAccounts.FirstOrDefault(u => u.LoginName == "resource");
        if (resUser == null)
        {
            context.UserAccounts.Add(new UserAccount
            {
                LoginName = "resource",
                Password = "password123",
                FullName = "Resource Tech",
                Email = "tech@cafm.com",
                AccountProfile = "Resource",
                IntuitiveUserRole = "Resource",
                AccountDisabled = false,
                LockedOut = false,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now
            });
        }
        else
        {
            resUser.Password = "password123";
            resUser.AccountDisabled = false;
            resUser.LockedOut = false;
        }

        context.SaveChanges();
    }
}


