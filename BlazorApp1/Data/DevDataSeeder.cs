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
        // 1. Ensure Global Location (Top Parent) exists
        var mainLocation = context.Locations.FirstOrDefault(l => l.LocationCode == "SITE01");
        if (mainLocation == null)
        {
            mainLocation = new Location 
            { 
                Name = "Main Site", 
                LocationCode = "SITE01" 
            };
            context.Locations.Add(mainLocation);
            context.SaveChanges();
        }

        // 2. Ensure 20 Buildings exist for this Location
        var dummyBuildingNames = Enumerable.Range(1, 20).Select(i => $"Building {i:D2}").ToList();
        var existingBuildingsByName = context.Buildings
            .Where(b => dummyBuildingNames.Contains(b.Name))
            .ToDictionary(b => b.Name, b => b);

        var buildings = new List<Building>();
        for (int i = 1; i <= 20; i++)
        {
            var buildingName = $"Building {i:D2}";
            if (existingBuildingsByName.TryGetValue(buildingName, out var building))
            {
                // Fix existing building code if it doesn't have Location prefix
                if (!building.BuildingCode.StartsWith(mainLocation.LocationCode, StringComparison.OrdinalIgnoreCase))
                {
                    building.BuildingCode = $"{mainLocation.LocationCode}-{building.BuildingCode}";
                    building.ModifiedDate = DateTime.Now;
                }
                building.LocationId = mainLocation.Id;
                buildings.Add(building);
                continue;
            }

            building = new Building
            {
                Name = buildingName,
                BuildingCode = $"{mainLocation.LocationCode}-B{i:D2}", // Full hierarchical prefix
                LocationId = mainLocation.Id,
                IsActive = true,
                CreatedDate = DateTime.Now
            };
            buildings.Add(building);
            context.Buildings.Add(building);
        }
        context.SaveChanges();

        // 3. Ensure Floors, Rooms, and Assets follow
        // For development, we'll seed a few levels per building to verify UI hierarchy
        foreach (var building in buildings)
        {
            // Seed 2 Floors per building - MUST use F prefix
            var floors = context.Floors.Where(f => f.BuildingId == building.Id).ToList();
            // FloorCode inherits full BuildingCode prefix - ALWAYS use F prefix
            var f1Code = $"{building.BuildingCode}-FG";   // e.g., SITE01-B01-FG
            var f2Code = $"{building.BuildingCode}-F01";  // e.g., SITE01-B01-F01

            if (!context.Floors.Any(f => f.FloorCode == f1Code))
            {
                context.Floors.Add(new Floor { Name = "Ground Floor", FloorCode = f1Code, BuildingId = building.Id });
            }
            if (!context.Floors.Any(f => f.FloorCode == f2Code))
            {
                context.Floors.Add(new Floor { Name = "First Floor", FloorCode = f2Code, BuildingId = building.Id });
            }
            context.SaveChanges();
            floors = context.Floors.Where(f => f.BuildingId == building.Id).ToList();

            // Seed 2 Rooms per Floor - RoomCode inherits full FloorCode prefix
            foreach (var floor in floors)
            {
                var rooms = context.Rooms.Where(r => r.FloorId == floor.Id).ToList();
                var r1Code = $"{floor.FloorCode}-R01";  // e.g., SITE01-B01-G-R01
                var r2Code = $"{floor.FloorCode}-R02";  // e.g., SITE01-B01-G-R02

                if (!context.Rooms.Any(r => r.RoomCode == r1Code))
                {
                    context.Rooms.Add(new Room { Name = $"Room {floor.FloorCode}-01", RoomCode = r1Code, FloorId = floor.Id });
                }
                if (!context.Rooms.Any(r => r.RoomCode == r2Code))
                {
                    context.Rooms.Add(new Room { Name = $"Room {floor.FloorCode}-02", RoomCode = r2Code, FloorId = floor.Id });
                }
                context.SaveChanges();
                rooms = context.Rooms.Where(r => r.FloorId == floor.Id).ToList();

                // Seed 1 Asset per Room - AssetCode inherits full RoomCode prefix
                foreach (var room in rooms)
                {
                    if (!context.Assets.Any(a => a.RoomId == room.Id))
                    {
                        context.Assets.Add(new Asset
                        {
                            AssetName = $"Asset {room.RoomCode}-A1",
                            AssetCode = $"{room.RoomCode}-AST1",  // Full hierarchy: LOC-BLD-FLR-RM-AST
                            RoomId = room.Id,
                            CreatedDate = DateTime.Now
                        });
                    }
                }
            }
        }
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

        SeedResourceUser(context, "resource", "Resource Tech", "tech@cafm.com");
        SeedResourceUser(context, "tech1", "Technician One", "tech1@cafm.com");
        SeedResourceUser(context, "tech2", "Technician Two", "tech2@cafm.com");
        SeedResourceUser(context, "tech3", "Technician Three", "tech3@cafm.com");
        SeedResourceUser(context, "tech4", "Technician Four", "tech4@cafm.com");

        context.SaveChanges();

        // 5. Seed SLA Priority Configurations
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
