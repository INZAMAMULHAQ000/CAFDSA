using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;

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
    public DbSet<Priority> Priorities { get; set; }
    public DbSet<SlaType> SlaTypes { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Discipline> Disciplines { get; set; }
    public DbSet<LevelOfCompletion> LevelOfCompletions { get; set; }
    public DbSet<FaultCode> FaultCodes { get; set; }
    public DbSet<CostCentre> CostCentres { get; set; }
    public DbSet<CostCode> CostCodes { get; set; }
    public DbSet<UserDefinedItem> UserDefinedItems { get; set; }
    public DbSet<ReporterProfile> ReporterProfiles { get; set; }
    public DbSet<ReporterProfileGeneral> ReporterProfilesGeneral { get; set; }
    public DbSet<ReporterProfileEmployment> ReporterProfilesEmployment { get; set; }
    public DbSet<ReporterProfileNote> ReporterProfilesNotes { get; set; }
    public DbSet<CommunicationPreference> CommunicationPreferences { get; set; }
    public DbSet<ContactPreference> ContactPreferences { get; set; }
    public DbSet<ReporterProfileCommunication> ReporterProfilesCommunications { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Element> Elements { get; set; }
    public DbSet<DeptGroup> DeptGroups { get; set; }
    public DbSet<Country> Countries { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<CompanyAddress> CompanyAddresses { get; set; }
    public DbSet<CompanyFinancial> CompanyFinancials { get; set; }
    public DbSet<CompanyInsurance> CompanyInsurances { get; set; }
    public DbSet<UserAccount> UserAccounts { get; set; }
    public DbSet<Skill> Skills { get; set; }
    public DbSet<ContractOption> ContractOptions { get; set; }
    public DbSet<TaskEventMatrix> TaskEventMatrices { get; set; }
    public DbSet<ContractGatewayOption> ContractGatewayOptions { get; set; }
    public DbSet<ContractCostCalcType> ContractCostCalcTypes { get; set; }
    public DbSet<ContractAutoDespatchOption> ContractAutoDespatchOptions { get; set; }
    public DbSet<WeekDay> WeekDays { get; set; }
    public DbSet<MonthOfYear> MonthsOfYear { get; set; }
    public DbSet<PpmIssueTemplate> PpmIssueTemplates { get; set; }
    public DbSet<ContractPurchasing> ContractPurchasing { get; set; }
    public DbSet<AutoCreateTaskPoOption> AutoCreateTaskPoOptions { get; set; }
    public DbSet<SorApprovalSource> SorApprovalSources { get; set; }
    public DbSet<ContractContractHours> ContractHours { get; set; }
    public DbSet<ServicePaymentType> ServicePaymentTypes { get; set; }
    public DbSet<ContractPaymentMechanism> ContractPaymentMechanisms { get; set; }
    public DbSet<LocationGeneral> LocationsGeneral { get; set; }
    public DbSet<Floor> Floors { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Asset> Assets { get; set; }
    public DbSet<Area> Areas { get; set; }
    public DbSet<Calendar> Calendars { get; set; }
    public DbSet<LocationalStatus> LocationalStatuses { get; set; }
    public DbSet<LocationType> LocationTypes { get; set; }
    public DbSet<SpaceFunction> SpaceFunctions { get; set; }
    public DbSet<LocationCondition> LocationConditions { get; set; }
    public DbSet<LocationOther> LocationsOther { get; set; }
    public DbSet<LocationNote> LocationsNotes { get; set; }
    public DbSet<ChargePeriodType> ChargePeriodTypes { get; set; }
    public DbSet<BuildingGeneral> BuildingsGeneral { get; set; }
    public DbSet<BuildingDetails> BuildingsDetails { get; set; }
    public DbSet<BuildingGeographic> BuildingsGeographic { get; set; }
    public DbSet<BuildingOther> BuildingsOther { get; set; }
    public DbSet<BuildingNote> BuildingsNotes { get; set; }
    public DbSet<BuildingComplex> BuildingComplexes { get; set; }
    public DbSet<TimeZoneLookup> TimeZoneLookups { get; set; }
    public DbSet<BuildingType> BuildingTypes { get; set; }
    public DbSet<BuildingClient> BuildingClients { get; set; }
    public DbSet<BuildingBranch> BuildingBranches { get; set; }
    public DbSet<UniversalLookup> UniversalLookups { get; set; }
    public DbSet<WorkOrderEvent> WorkOrderEvents { get; set; }
    public DbSet<WorkOrderAction> WorkOrderActions { get; set; }
    public DbSet<WorkOrderTimeRecord> TimeRecords { get; set; }
    public DbSet<WorkOrderAssignmentHistory> WorkOrderAssignmentHistories { get; set; }
    public DbSet<WorkOrderResource> WorkOrderResources { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<WorkOrderRequirement> WorkOrderRequirements { get; set; }
    public DbSet<WorkOrderDocument> WorkOrderDocuments { get; set; }
    public DbSet<ServiceType> ServiceTypes { get; set; }
    public DbSet<IssueDescription> IssueDescriptions { get; set; }
    public DbSet<WorkOrderMaterial> WorkOrderMaterials { get; set; }
    public DbSet<SLAPriorityConfig> SLAPriorityConfigs { get; set; }
    public DbSet<WorkOrderActionImage> WorkOrderActionImages { get; set; }
    public DbSet<PpmPlan> PpmPlans { get; set; }
    public DbSet<JobPlan> JobPlans { get; set; }
    public DbSet<JobPlanStep> JobPlanSteps { get; set; }
    public DbSet<WorkOrderStep> WorkOrderSteps { get; set; }

    /// <summary>Audit trail for Variation Work Order changes (V7.md).</summary>
    public DbSet<VariationAuditLog> VariationAuditLogs { get; set; }

    // People Management System
    public DbSet<Person> People { get; set; }
    public DbSet<PersonRole> PersonRoles { get; set; }
    public DbSet<EmployeeRole> EmployeeRoles { get; set; }
    public DbSet<Trade> Trades { get; set; }
    public DbSet<EmployeeDetails> EmployeeDetails { get; set; }
    public DbSet<CustomerDetails> CustomerDetails { get; set; }
    public DbSet<VendorDetails> VendorDetails { get; set; }









    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure 1-to-1 relationships for Reporter Profile tabs
        modelBuilder.Entity<ReporterProfile>().ToTable("reporter_profiles")
            .HasOne(p => p.General)
            .WithOne(g => g.ReporterProfile)
            .HasForeignKey<ReporterProfileGeneral>(g => g.ReporterProfileId);

        modelBuilder.Entity<ReporterProfileGeneral>().ToTable("reporter_profiles_general");

        modelBuilder.Entity<ReporterProfile>().ToTable("reporter_profiles")
            .HasOne(p => p.Employment)
            .WithOne(e => e.ReporterProfile)
            .HasForeignKey<ReporterProfileEmployment>(e => e.ReporterProfileId);

        modelBuilder.Entity<ReporterProfileEmployment>().ToTable("reporter_profile_employment");

        modelBuilder.Entity<ReporterProfile>().ToTable("reporter_profiles")
            .HasOne(p => p.Notes)
            .WithOne(n => n.ReporterProfile)
            .HasForeignKey<ReporterProfileNote>(n => n.ReporterProfileId);

        modelBuilder.Entity<ReporterProfileNote>().ToTable("reporter_profile_notes");

        modelBuilder.Entity<ReporterProfile>().ToTable("reporter_profiles")
            .HasOne(p => p.Communication)
            .WithOne(c => c.ReporterProfile)
            .HasForeignKey<ReporterProfileCommunication>(c => c.ReporterProfileId);

        modelBuilder.Entity<ReporterProfileCommunication>().ToTable("reporter_profile_communications");

        modelBuilder.Entity<CommunicationPreference>().ToTable("communication_preferences");
        modelBuilder.Entity<ContactPreference>().ToTable("contact_preferences");
        modelBuilder.Entity<Department>().ToTable("departments");
        modelBuilder.Entity<Element>().ToTable("elements");
        modelBuilder.Entity<DeptGroup>().ToTable("dept_groups");

        // Configure Company relationships
        modelBuilder.Entity<Company>().ToTable("companies")
            .HasOne(c => c.Financials)
            .WithOne(f => f.Company)
            .HasForeignKey<CompanyFinancial>(f => f.CompanyID);

        modelBuilder.Entity<Company>().ToTable("companies")
            .HasMany(c => c.Addresses)
            .WithOne(a => a.Company)
            .HasForeignKey(a => a.CompanyID);

        modelBuilder.Entity<Company>().ToTable("companies")
            .HasOne(c => c.Insurance)
            .WithOne(i => i.Company)
            .HasForeignKey<CompanyInsurance>(i => i.CompanyID);

        modelBuilder.Entity<CompanyAddress>().ToTable("company_addresses");
        modelBuilder.Entity<CompanyFinancial>().ToTable("company_financials");
        modelBuilder.Entity<CompanyInsurance>().ToTable("company_insurances");
        modelBuilder.Entity<Country>().ToTable("countries");
        modelBuilder.Entity<UserAccount>().ToTable("user_accounts");

        modelBuilder.Entity<WorkOrderEvent>().ToTable("work_order_events")
            .HasIndex(e => e.WorkOrderId);

        modelBuilder.Entity<WorkOrderAction>().ToTable("work_order_actions")
            .HasIndex(a => a.WorkOrderId);

        modelBuilder.Entity<WorkOrderAction>()
            .HasOne(a => a.AssignedToUser)
            .WithMany()
            .HasForeignKey(a => a.AssignedToUserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<WorkOrderTimeRecord>().ToTable("work_order_time_records")
            .HasOne(e => e.WorkOrder)
            .WithMany(w => w.TimeRecords)
            .HasForeignKey(e => e.WorkOrderId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkOrderTimeRecord>()
            .HasOne(e => e.User)
            .WithMany(u => u.TimeRecords)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkOrder>()
            .HasOne(w => w.AssignedUser)
            .WithMany()
            .HasForeignKey(w => w.AssignedUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Variation Work Orders self-reference mapping
        modelBuilder.Entity<WorkOrder>()
            .HasOne(w => w.ParentWorkOrder)
            .WithMany(w => w.VariationWorkOrders)
            .HasForeignKey(w => w.ParentWorkOrderId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<WorkOrderResource>().ToTable("work_order_resources")
            .HasOne(r => r.WorkOrder)
            .WithMany(w => w.WorkOrderResources)
            .HasForeignKey(r => r.WorkOrderId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkOrderResource>()
            .HasIndex(r => new { r.WorkOrderId, r.UserId })
            .IsUnique()
            .HasDatabaseName("UX_work_order_resources_WorkOrderId_UserId");

        modelBuilder.Entity<WorkOrderResource>()
            .HasOne(r => r.UserAccount)
            .WithMany(u => u.WorkOrderResources)
            .HasForeignKey(r => r.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkOrderAssignmentHistory>().ToTable("work_order_assignment_history")
            .HasOne(h => h.WorkOrder)
            .WithMany(w => w.AssignmentHistories)
            .HasForeignKey(h => h.WorkOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<WorkOrderAssignmentHistory>()
            .HasOne(h => h.FromUser)
            .WithMany()
            .HasForeignKey(h => h.FromUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkOrderAssignmentHistory>()
            .HasOne(h => h.ToUser)
            .WithMany()
            .HasForeignKey(h => h.ToUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkOrderAssignmentHistory>()
            .HasOne(h => h.ChangedByUser)
            .WithMany()
            .HasForeignKey(h => h.ChangedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Notification>().ToTable("notifications")
            .HasOne(n => n.UserAccount)
            .WithMany()
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Notification>()
            .HasIndex(n => n.UserId)
            .HasDatabaseName("IX_notifications_UserId");

        modelBuilder.Entity<Notification>()
            .HasIndex(n => n.IsRead)
            .HasDatabaseName("IX_notifications_IsRead");
        
        modelBuilder.Entity<WorkOrderRequirement>().ToTable("work_order_requirements")
            .HasOne(r => r.WorkOrder)
            .WithMany(w => w.Requirements)
            .HasForeignKey(r => r.WorkOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<WorkOrderDocument>().ToTable("work_order_documents")
            .HasOne(d => d.WorkOrder)
            .WithMany(w => w.Documents)
            .HasForeignKey(d => d.WorkOrderId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkOrderDocument>()
            .HasOne(d => d.UploadedByUser)
            .WithMany(u => u.Documents)
            .HasForeignKey(d => d.UploadedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Notification>()
            .HasOne(n => n.RelatedWorkOrder)
            .WithMany()
            .HasForeignKey(n => n.RelatedWorkOrderId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<WorkOrderMaterial>().ToTable("work_order_materials")
            .HasOne(m => m.WorkOrder)
            .WithMany(w => w.Materials)
            .HasForeignKey(m => m.WorkOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<WorkOrderMaterial>()
            .HasOne(m => m.UsedByUser)
            .WithMany(u => u.Materials)
            .HasForeignKey(m => m.UsedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkOrderMaterial>()
            .HasOne(m => m.AssignedToUser)
            .WithMany()
            .HasForeignKey(m => m.AssignedToUserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<WorkOrderActionImage>().ToTable("work_order_action_images")
            .HasOne(i => i.WorkOrder)
            .WithMany(w => w.ActionImages)
            .HasForeignKey(i => i.WorkOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<WorkOrderActionImage>()
            .HasOne(i => i.Action)
            .WithMany()
            .HasForeignKey(i => i.ActionId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<WorkOrderActionImage>()
            .HasOne(i => i.UploadedByUser)
            .WithMany()
            .HasForeignKey(i => i.UploadedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkOrderActionImage>()
            .HasIndex(i => i.WorkOrderId)
            .HasDatabaseName("IX_action_images_WorkOrderId");

        // ── Variation Audit Log (V7.md) ──────────────────────────────────────
        modelBuilder.Entity<VariationAuditLog>().ToTable("variation_audit_logs");

        modelBuilder.Entity<VariationAuditLog>()
            .HasOne(a => a.VariationWorkOrder)
            .WithMany(w => w.VariationAuditLogs)
            .HasForeignKey(a => a.VariationWorkOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VariationAuditLog>()
            .HasOne(a => a.User)
            .WithMany()
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<VariationAuditLog>()
            .HasIndex(a => a.VariationWorkOrderId)
            .HasDatabaseName("IX_variation_audit_logs_VariationWorkOrderId");

        modelBuilder.Entity<VariationAuditLog>()
            .HasIndex(a => a.Timestamp)
            .HasDatabaseName("IX_variation_audit_logs_Timestamp");

        // Soft-delete: DeletedByUser FK on WorkOrder (V7.md)
        modelBuilder.Entity<WorkOrder>()
            .HasOne(w => w.DeletedByUser)
            .WithMany()
            .HasForeignKey(w => w.DeletedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure Manager relationship (self-referencing via Employment)
        modelBuilder.Entity<ReporterProfileEmployment>()
            .HasOne(e => e.Manager)
            .WithMany()
            .HasForeignKey(e => e.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Priority>().HasData(
            new Priority { Id = 1, Code = "P1", Name = "Critical", SchedulingWeight = 100 },
            new Priority { Id = 2, Code = "P2", Name = "High", SchedulingWeight = 80 },
            new Priority { Id = 3, Code = "P3", Name = "Medium", SchedulingWeight = 50 },
            new Priority { Id = 4, Code = "P4", Name = "Low", SchedulingWeight = 20 }
        );

        modelBuilder.Entity<SlaType>().ToTable("sla_types");
        modelBuilder.Entity<SlaType>().HasData(
            new SlaType { Id = 1, Name = "Standard SLA" },
            new SlaType { Id = 2, Name = "Emergency SLA" },
            new SlaType { Id = 3, Name = "Planned SLA" },
            new SlaType { Id = 4, Name = "Contract SLA" }
        );

        // Seed data for initial dropdowns
        modelBuilder.Entity<Location>().HasData(
            new Location { Id = 1, Name = "Main Site", LocationCode = "SITE01" }
        );

        modelBuilder.Entity<Building>().HasData(
            new Building { Id = 1, Name = "Main Campus", BuildingCode = "SITE01-MC01", LocationId = 1 },
            new Building { Id = 2, Name = "Research Lab", BuildingCode = "SITE01-RL02", LocationId = 1 },
            new Building { Id = 3, Name = "Admin Office", BuildingCode = "SITE01-AO03", LocationId = 1 },
            new Building { Id = 4, Name = "Building 4", BuildingCode = "SITE01-B04", LocationId = 1 },
            new Building { Id = 5, Name = "Building 5", BuildingCode = "SITE01-B05", LocationId = 1 },
            new Building { Id = 6, Name = "Building 6", BuildingCode = "SITE01-B06", LocationId = 1 },
            new Building { Id = 7, Name = "Building 7", BuildingCode = "SITE01-B07", LocationId = 1 },
            new Building { Id = 8, Name = "Building 8", BuildingCode = "SITE01-B08", LocationId = 1 },
            new Building { Id = 9, Name = "Building 9", BuildingCode = "SITE01-B09", LocationId = 1 },
            new Building { Id = 10, Name = "Building 10", BuildingCode = "SITE01-B10", LocationId = 1 }
        );

        modelBuilder.Entity<Contract>().ToTable("contracts", "dbo");

        modelBuilder.Entity<Contract>().HasData(
            Enumerable.Range(1, 10).Select(i => new Contract { ContractId = i, Title = $"Contract {i}", Reference = $"REF-{i:000}", IsActive = true, CreatedDate = DateTime.Now }).ToArray()
        );

        modelBuilder.Entity<Contract>()
            .HasOne(c => c.Options)
            .WithOne(o => o.Contract)
            .HasForeignKey<ContractOption>(o => o.ContractId);

        modelBuilder.Entity<ContractOption>().ToTable("contract_options");
        modelBuilder.Entity<TaskEventMatrix>().ToTable("task_event_matrices");
        modelBuilder.Entity<ContractGatewayOption>().ToTable("contract_gateway_options");
        modelBuilder.Entity<ContractCostCalcType>().ToTable("contract_cost_calc_types");
        modelBuilder.Entity<ContractAutoDespatchOption>().ToTable("contract_auto_despatch_options");
        modelBuilder.Entity<WeekDay>().ToTable("week_days");
        modelBuilder.Entity<MonthOfYear>().ToTable("months_of_year");
        modelBuilder.Entity<PpmIssueTemplate>().ToTable("ppm_issue_templates");
        modelBuilder.Entity<ContractPurchasing>().ToTable("contract_purchasing");
        modelBuilder.Entity<ContractContractHours>().ToTable("contract_contract_hours");

        modelBuilder.Entity<AutoCreateTaskPoOption>().ToTable("auto_create_task_po_options");
        modelBuilder.Entity<SorApprovalSource>().ToTable("sor_approval_sources");

        modelBuilder.Entity<Contract>()
            .HasOne(c => c.Purchasing)
            .WithOne(p => p.Contract)
            .HasForeignKey<ContractPurchasing>(p => p.ContractId);

        modelBuilder.Entity<Contract>()
            .HasOne(c => c.ContractHours)
            .WithOne(h => h.Contract)
            .HasForeignKey<ContractContractHours>(h => h.ContractId);

        modelBuilder.Entity<Contract>()
            .HasOne(c => c.PaymentMechanism)
            .WithOne(pm => pm.Contract)
            .HasForeignKey<ContractPaymentMechanism>(pm => pm.ContractId);

        modelBuilder.Entity<ServicePaymentType>().ToTable("service_payment_types");
        modelBuilder.Entity<ContractPaymentMechanism>().ToTable("contract_payment_mechanism");

        // Location General configuration
        modelBuilder.Entity<Location>().ToTable("Locations");

        modelBuilder.Entity<Location>()
            .HasIndex(l => l.LocationCode)
            .IsUnique()
            .HasDatabaseName("UX_Locations_LocationCode");

        modelBuilder.Entity<Location>()
            .Property(l => l.LocationCode)
            .IsRequired()
            .HasMaxLength(50);


        modelBuilder.Entity<Location>().ToTable("Locations")
            .HasOne(l => l.General)
            .WithOne(g => g.Location)
            .HasForeignKey<LocationGeneral>(g => g.LocationId);

        modelBuilder.Entity<LocationGeneral>().ToTable("location_general");
        modelBuilder.Entity<Floor>().ToTable("floors");
        modelBuilder.Entity<Area>().ToTable("areas");
        modelBuilder.Entity<Calendar>().ToTable("calendars");
        modelBuilder.Entity<LocationalStatus>().ToTable("locational_status");
        modelBuilder.Entity<LocationType>().ToTable("location_types");
        modelBuilder.Entity<SpaceFunction>().ToTable("space_functions");
        modelBuilder.Entity<LocationCondition>().ToTable("location_conditions");

        // Location Other configuration
        modelBuilder.Entity<Location>().ToTable("Locations")
            .HasOne(l => l.Other)
            .WithOne(o => o.Location)
            .HasForeignKey<LocationOther>(o => o.LocationId);

        modelBuilder.Entity<LocationOther>().ToTable("location_other");
        modelBuilder.Entity<ChargePeriodType>().ToTable("charge_period_types");

        // Location Notes configuration
        modelBuilder.Entity<Location>().ToTable("Locations")
            .HasOne(l => l.Notes)
            .WithOne(n => n.Location)
            .HasForeignKey<LocationNote>(n => n.LocationId);

        modelBuilder.Entity<LocationNote>().ToTable("location_notes");

        // Building configuration
        modelBuilder.Entity<Building>()
            .HasIndex(b => b.BuildingCode)
            .IsUnique()
            .HasDatabaseName("UX_Buildings_BuildingCode");

        modelBuilder.Entity<Building>()
            .Property(b => b.BuildingCode)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<Building>()
            .HasOne(b => b.Location)
            .WithMany(l => l.Buildings)
            .HasForeignKey(b => b.LocationId)
            .OnDelete(DeleteBehavior.Restrict);

        // Building configuration — strict 1:1 with unique index on BuildingId
        modelBuilder.Entity<Building>().ToTable("Buildings")
            .HasOne(b => b.General)
            .WithOne(g => g.Building)
            .HasForeignKey<BuildingGeneral>(g => g.BuildingId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<BuildingGeneral>().ToTable("building_general");
        modelBuilder.Entity<BuildingGeneral>()
            .HasIndex(g => g.BuildingId)
            .IsUnique()
            .HasDatabaseName("UX_building_general_BuildingId");

        modelBuilder.Entity<Building>().ToTable("Buildings")
            .HasOne(b => b.Details)
            .WithOne(d => d.Building)
            .HasForeignKey<BuildingDetails>(d => d.BuildingId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<BuildingDetails>().ToTable("building_details");
        modelBuilder.Entity<BuildingDetails>()
            .HasIndex(d => d.BuildingId)
            .IsUnique()
            .HasDatabaseName("UX_building_details_BuildingId");

        modelBuilder.Entity<Building>().ToTable("Buildings")
            .HasOne(b => b.Geographic)
            .WithOne(g => g.Building)
            .HasForeignKey<BuildingGeographic>(g => g.BuildingId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<BuildingGeographic>().ToTable("building_geographic");
        modelBuilder.Entity<BuildingGeographic>()
            .HasIndex(g => g.BuildingId)
            .IsUnique()
            .HasDatabaseName("UX_building_geographic_BuildingId");

        modelBuilder.Entity<BuildingGeographic>()
            .Property(g => g.Latitude)
            .HasPrecision(10, 6);

        modelBuilder.Entity<BuildingGeographic>()
            .Property(g => g.Longitude)
            .HasPrecision(10, 6);

        modelBuilder.Entity<BuildingGeographic>()
            .Property(g => g.Elevation)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Building>().ToTable("Buildings")
            .HasOne(b => b.Other)
            .WithOne(o => o.Building)
            .HasForeignKey<BuildingOther>(o => o.BuildingId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<BuildingOther>().ToTable("building_other");
        modelBuilder.Entity<BuildingOther>()
            .HasIndex(o => o.BuildingId)
            .IsUnique()
            .HasDatabaseName("UX_building_other_BuildingId");

        modelBuilder.Entity<Building>().ToTable("Buildings")
            .HasOne(b => b.Notes)
            .WithOne(n => n.Building)
            .HasForeignKey<BuildingNote>(n => n.BuildingId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<BuildingNote>().ToTable("building_notes")
            .HasKey(n => n.BuildingId);

        modelBuilder.Entity<BuildingComplex>().ToTable("building_complexes");
        modelBuilder.Entity<TimeZoneLookup>().ToTable("time_zone_lookups");
        modelBuilder.Entity<BuildingType>().ToTable("building_types");
        modelBuilder.Entity<BuildingClient>().ToTable("building_clients");
        modelBuilder.Entity<BuildingBranch>().ToTable("building_branches");


        modelBuilder.Entity<ContractGatewayOption>().HasData(
            new ContractGatewayOption { Id = 1, Name = "Yes" },
            new ContractGatewayOption { Id = 2, Name = "No" }
        );
        modelBuilder.Entity<ContractCostCalcType>().HasData(
            new ContractCostCalcType { Id = 1, Name = "Distribute from Task Estimates" },
            new ContractCostCalcType { Id = 2, Name = "Fixed Cost" },
            new ContractCostCalcType { Id = 3, Name = "Time and Materials" }
        );
        modelBuilder.Entity<ContractAutoDespatchOption>().HasData(
            new ContractAutoDespatchOption { Id = 1, Name = "Despatch Manually Only" },
            new ContractAutoDespatchOption { Id = 2, Name = "Auto Despatch" }
        );
        modelBuilder.Entity<WeekDay>().HasData(
            new WeekDay { Id = 1, Name = "Monday" },
            new WeekDay { Id = 2, Name = "Tuesday" },
            new WeekDay { Id = 3, Name = "Wednesday" },
            new WeekDay { Id = 4, Name = "Thursday" },
            new WeekDay { Id = 5, Name = "Friday" },
            new WeekDay { Id = 6, Name = "Saturday" },
            new WeekDay { Id = 7, Name = "Sunday" }
        );
        modelBuilder.Entity<MonthOfYear>().HasData(
            new MonthOfYear { Id = 1, Name = "January" },
            new MonthOfYear { Id = 2, Name = "February" },
            new MonthOfYear { Id = 3, Name = "March" },
            new MonthOfYear { Id = 4, Name = "April" },
            new MonthOfYear { Id = 5, Name = "May" },
            new MonthOfYear { Id = 6, Name = "June" },
            new MonthOfYear { Id = 7, Name = "July" },
            new MonthOfYear { Id = 8, Name = "August" },
            new MonthOfYear { Id = 9, Name = "September" },
            new MonthOfYear { Id = 10, Name = "October" },
            new MonthOfYear { Id = 11, Name = "November" },
            new MonthOfYear { Id = 12, Name = "December" }
        );
        modelBuilder.Entity<TaskEventMatrix>().HasData(
            new TaskEventMatrix { Id = 1, Name = "Standard Matrix" },
            new TaskEventMatrix { Id = 2, Name = "Strict Matrix" }
        );
        modelBuilder.Entity<PpmIssueTemplate>().HasData(
            new PpmIssueTemplate { Id = 1, Name = "Standard Template" },
            new PpmIssueTemplate { Id = 2, Name = "Safety Check Template" }
        );

        modelBuilder.Entity<AutoCreateTaskPoOption>().HasData(
            new AutoCreateTaskPoOption { Id = 1, Name = "Not Enabled" },
            new AutoCreateTaskPoOption { Id = 2, Name = "Enabled (Manual)" },
            new AutoCreateTaskPoOption { Id = 3, Name = "Enabled (Automatic)" }
        );

        modelBuilder.Entity<SorApprovalSource>().HasData(
            new SorApprovalSource { Id = 1, Name = "All Sources" },
            new SorApprovalSource { Id = 2, Name = "Internal Only" },
            new SorApprovalSource { Id = 3, Name = "External Only" },
            new SorApprovalSource { Id = 4, Name = "Selected Source Only" }
        );

        modelBuilder.Entity<Reporter>().HasData(
            new Reporter { Id = 1, FirstName = "Mohammed", LastName = "Ali", Email = "mohammed@example.com", Telephone = "1234567", BuildingId = 1, StaffId = "S001" },
            new Reporter { Id = 2, FirstName = "Ahmed", LastName = "Khan", Email = "ahmed@example.com", Telephone = "7654321", BuildingId = 2, StaffId = "S002" }
        );

        // Seed data for categories based on user's reference image
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Code = "MECH", Description = "Mechanical" },
            new Category { Id = 2, Code = "HVAC", Description = "Heating Ventillation Air-Conditioning" },
            new Category { Id = 3, Code = "CHWS", Description = "Chilled Water Systems" },
            new Category { Id = 4, Code = "ELEC", Description = "Electrical Systems" },
            new Category { Id = 5, Code = "PLMB", Description = "Plumbing Systems" },
            new Category { Id = 6, Code = "ELVV", Description = "Elevators & Vertical Transport" },
            new Category { Id = 7, Code = "ARC", Description = "Architectural Assets" },
            new Category { Id = 8, Code = "CVL", Description = "Civil Assets" },
            new Category { Id = 9, Code = "STR", Description = "Structural Assets" },
            new Category { Id = 10, Code = "ICT", Description = "Information & Communication Technology" },
            new Category { Id = 11, Code = "SEC", Description = "Security Systems" },
            new Category { Id = 12, Code = "FLS", Description = "Fire & Life Safety" },
            new Category { Id = 13, Code = "VEH", Description = "Buggies & Operational Vehicles" },
            new Category { Id = 14, Code = "BIO", Description = "Biological Assets" },
            new Category { Id = 15, Code = "TOOL", Description = "Operational Tools & Cleaning Equipement" }
        );

        // Seed data for Disciplines
        modelBuilder.Entity<Discipline>().HasData(
            new Discipline { Id = 1, Code = "Audit & Compliance", Name = "HSE officer" },
            new Discipline { Id = 2, Code = "Audit & Compliance", Name = "QHSE Manager" },
            new Discipline { Id = 3, Code = "Civil", Name = "Building Trade" },
            new Discipline { Id = 4, Code = "Civil", Name = "Tile Installer" },
            new Discipline { Id = 5, Code = "Civil", Name = "Painter" },
            new Discipline { Id = 6, Code = "Civil", Name = "Masonry / Plasterer" },
            new Discipline { Id = 7, Code = "Civil", Name = "Glazier" },
            new Discipline { Id = 8, Code = "Civil", Name = "Civil Technician" },
            new Discipline { Id = 9, Code = "Civil", Name = "Civil Supervisor" },
            new Discipline { Id = 10, Code = "Civil", Name = "Carpenter" },
            new Discipline { Id = 11, Code = "Contractor", Name = "Lift Contractor" },
            new Discipline { Id = 12, Code = "Contractor", Name = "Pest Control" },
            new Discipline { Id = 13, Code = "Contractor", Name = "Security Services" },
            new Discipline { Id = 14, Code = "Contractor", Name = "Landscaping Contractor" },
            new Discipline { Id = 15, Code = "Contractor", Name = "Energy Management" },
            new Discipline { Id = 16, Code = "Contractor", Name = "Waste Management" },
            new Discipline { Id = 17, Code = "Engineer", Name = "Controls Engineer" },
            new Discipline { Id = 18, Code = "External", Name = "Courier" },
            new Discipline { Id = 19, Code = "Fire Life Safety", Name = "Fire Marshall" },
            new Discipline { Id = 20, Code = "Fire Life Safety", Name = "Fire Fighting Technician" },
            new Discipline { Id = 21, Code = "Food and Beverage", Name = "Catering General" },
            new Discipline { Id = 22, Code = "Gas Service", Name = "Gas Engineer" },
            new Discipline { Id = 23, Code = "Gas Service", Name = "Gas Safe" }
        );

        // Seed data for LevelOfCompletion (LoC)
        modelBuilder.Entity<LevelOfCompletion>().HasData(
            new LevelOfCompletion { Id = 1, Code = "ACCESS", Name = "Denied Access" },
            new LevelOfCompletion { Id = 2, Code = "BUSINESS PROCESS WORKFLOW", Name = "ACCESS DENIED" },
            new LevelOfCompletion { Id = 3, Code = "CANCELLED", Name = "Cancelled by FM" },
            new LevelOfCompletion { Id = 4, Code = "CANCELLED", Name = "Cancelled by Requestor" },
            new LevelOfCompletion { Id = 5, Code = "CANCELLED", Name = "Cancelled by Engineer/Technician" },
            new LevelOfCompletion { Id = 6, Code = "CANCELLED", Name = "Cancelled as Duplicate" },
            new LevelOfCompletion { Id = 7, Code = "CON1", Name = "Invoice Submitted" },
            new LevelOfCompletion { Id = 8, Code = "EOT", Name = "Extension of Time Requested" },
            new LevelOfCompletion { Id = 9, Code = "EVOGO", Name = "Accepted" },
            new LevelOfCompletion { Id = 10, Code = "EVOGO", Name = "Arrived" },
            new LevelOfCompletion { Id = 11, Code = "EVOGO", Name = "Asset Linked" },
            new LevelOfCompletion { Id = 12, Code = "EVOGO", Name = "Asset Unlinked" },
            new LevelOfCompletion { Id = 13, Code = "EVOGO", Name = "Attendance Confirmed" },
            new LevelOfCompletion { Id = 14, Code = "EVOGO", Name = "Attendance Not Confirmed" },
            new LevelOfCompletion { Id = 15, Code = "EVOGO", Name = "Completed" },
            new LevelOfCompletion { Id = 16, Code = "EVOGO", Name = "Contained" },
            new LevelOfCompletion { Id = 17, Code = "EVOGO", Name = "Hazard Identification" },
            new LevelOfCompletion { Id = 18, Code = "EVOGO", Name = "Paused" },
            new LevelOfCompletion { Id = 19, Code = "EVOGO", Name = "Reassigned" },
            new LevelOfCompletion { Id = 20, Code = "EVOGO", Name = "Rejected" },
            new LevelOfCompletion { Id = 21, Code = "EVOGO", Name = "Resumed" },
            new LevelOfCompletion { Id = 22, Code = "EVOGO", Name = "Returned" },
            new LevelOfCompletion { Id = 23, Code = "EVOGO", Name = "Risk Assessment" },
            new LevelOfCompletion { Id = 24, Code = "EVOGO", Name = "Started" }
        );

        // Seed data for FaultCodes
        modelBuilder.Entity<FaultCode>().HasData(
            new FaultCode { Id = 1, Code = "Misuse", Description = "Asset not used as intended" },
            new FaultCode { Id = 2, Code = "No Fault Found", Description = "Unable to replicate issue" },
            new FaultCode { Id = 3, Code = "Old or Aged Equipmen", Description = "Equipme has passed life expenses and shoudl be considered for replacement" },
            new FaultCode { Id = 4, Code = "PPM", Description = "Planned Preventative Maintenance" },
            new FaultCode { Id = 5, Code = "Training", Description = "Operator training required/delivered" },
            new FaultCode { Id = 6, Code = "Vandalism", Description = "Euipemnt has been damaged by unknown agressor" }
        );

        modelBuilder.Entity<CostCentre>().HasData(
            new CostCentre { Id = 1, Key = "General", Name = "General", Area = "0", ShortDescription = "", Status = "Active" },
            new CostCentre { Id = 2, Key = "Repairs", Name = "Repairs", Area = "0", ShortDescription = "", Status = "Active" }
        );

        modelBuilder.Entity<CostCode>().HasData(
            new CostCode { Id = 1, Key = "CC-001", Code = "MAINT-01", Mandatory = "No", ShortDescription = "General Maintenance", GroupingCode = "MAINT" },
            new CostCode { Id = 2, Key = "CC-002", Code = "ELEC-01", Mandatory = "Yes", ShortDescription = "Electrical Repairs", GroupingCode = "ELEC" },
            new CostCode { Id = 3, Key = "CC-003", Code = "PLUM-01", Mandatory = "No", ShortDescription = "Plumbing Services", GroupingCode = "PLUM" }
        );

        modelBuilder.Entity<ServiceType>().ToTable("ServiceTypes");
        modelBuilder.Entity<ServiceType>().HasData(
            new ServiceType { Id = 1, Key = "RM", Description = "Reactive maintenance" },
            new ServiceType { Id = 2, Key = "CM", Description = "Corrective maintenance" },
            new ServiceType { Id = 3, Key = "PPM", Description = "Planned preventive maintenance" },
            new ServiceType { Id = 4, Key = "P(A)M", Description = "Proactive maintenance" }
        );

        modelBuilder.Entity<UserDefinedItem>().HasData(
            new UserDefinedItem { Id = 1, Name = "L1", Description = "L1 Description" },
            new UserDefinedItem { Id = 2, Name = "L2", Description = "L2 Description" },
            new UserDefinedItem { Id = 3, Name = "L3", Description = "L3 Description" },
            new UserDefinedItem { Id = 4, Name = "L4", Description = "L4 Description" },
            new UserDefinedItem { Id = 5, Name = "L5", Description = "L5 Description" },
            new UserDefinedItem { Id = 6, Name = "L6", Description = "L6 Description" },
            new UserDefinedItem { Id = 7, Name = "L7", Description = "L7 Description" },
            new UserDefinedItem { Id = 8, Name = "L8", Description = "L8 Description" },
            new UserDefinedItem { Id = 9, Name = "L9", Description = "L9 Description" },
            new UserDefinedItem { Id = 10, Name = "L10", Description = "L10 Description" }
        );

        modelBuilder.Entity<ReporterProfile>().HasData(
            new ReporterProfile
            {
                Id = 1,
                FirstName = "John",
                Surname = "Doe",
                Email1 = "john.doe@example.com",
                Mobile = "0501234567",
                JobTitle = "Facilities Manager",
                Company = "ABC Services"
            },
            new ReporterProfile
            {
                Id = 2,
                FirstName = "Jane",
                Surname = "Smith",
                Email1 = "jane.smith@example.com",
                Mobile = "0507654321",
                JobTitle = "Safety Officer",
                Company = "XYZ Corp"
            }
        );

        modelBuilder.Entity<Department>().HasData(
            new Department { Id = 1, Code = "HFM", Name = "Hard FM" },
            new Department { Id = 2, Code = "SFM", Name = "Soft FM" },
            new Department { Id = 3, Code = "SEC", Name = "Security" }
        );

        modelBuilder.Entity<Element>().HasData(
            new Element { Id = 1, Code = "EL01", Name = "Electrical" },
            new Element { Id = 2, Code = "PL01", Name = "Plumbing" },
            new Element { Id = 3, Code = "HVAC", Name = "HVAC" }
        );

        modelBuilder.Entity<DeptGroup>().HasData(
            new DeptGroup { Id = 1, Code = "GRP-A", Name = "Group A" },
            new DeptGroup { Id = 2, Code = "GRP-B", Name = "Group B" }
        );

        modelBuilder.Entity<CommunicationPreference>().HasData(
            new CommunicationPreference { Id = 1, Name = "Email" },
            new CommunicationPreference { Id = 2, Name = "Phone" },
            new CommunicationPreference { Id = 3, Name = "SMS" },
            new CommunicationPreference { Id = 4, Name = "In Person" },
            new CommunicationPreference { Id = 5, Name = "Portal Notification" }
        );

        modelBuilder.Entity<ContactPreference>().HasData(
            new ContactPreference { Id = 1, Name = "Office Hours Only" },
            new ContactPreference { Id = 2, Name = "Anytime" },
            new ContactPreference { Id = 3, Name = "Emergency Only" },
            new ContactPreference { Id = 4, Name = "No Phone Calls" },
            new ContactPreference { Id = 5, Name = "Email Only" }
        );

        modelBuilder.Entity<Skill>().HasData(
            new Skill { Id = 1, Name = "All Skills" },
            new Skill { Id = 2, Name = "Electrical" },
            new Skill { Id = 3, Name = "Mechanical" },
            new Skill { Id = 4, Name = "Plumbing" },
            new Skill { Id = 5, Name = "Carpentry" }
        );

        // Seed data for Location lookups - using hierarchical codes
        // Note: BuildingId=1 has BuildingCode="MC01" (from seed data), so FloorCode includes that prefix
        modelBuilder.Entity<Floor>().HasData(
            new Floor { Id = 1, Name = "Basement", FloorCode = "SITE01-MC01-F00", BuildingId = 1 },
            new Floor { Id = 2, Name = "Ground Floor", FloorCode = "SITE01-MC01-F01", BuildingId = 1 },
            new Floor { Id = 3, Name = "First Floor", FloorCode = "SITE01-MC01-F02", BuildingId = 1 },
            new Floor { Id = 4, Name = "Second Floor", FloorCode = "SITE01-MC01-F03", BuildingId = 1 }
        );

        modelBuilder.Entity<Area>().HasData(
            new Area { Id = 1, Name = "Common Area" },
            new Area { Id = 2, Name = "Restricted Area" },
            new Area { Id = 3, Name = "Public Space" }
        );

        modelBuilder.Entity<Calendar>().HasData(
            new Calendar { Id = 1, Name = "Academic Calendar" },
            new Calendar { Id = 2, Name = "Standard Working Days" },
            new Calendar { Id = 3, Name = "24/7 Support" }
        );

        modelBuilder.Entity<LocationalStatus>().HasData(
            new LocationalStatus { Id = 1, Name = "In Use" },
            new LocationalStatus { Id = 2, Name = "Out of Service" },
            new LocationalStatus { Id = 3, Name = "Under Maintenance" }
        );

        modelBuilder.Entity<LocationType>().HasData(
            new LocationType { Id = 1, Name = "Office" },
            new LocationType { Id = 2, Name = "Laboratory" },
            new LocationType { Id = 3, Name = "Classroom" },
            new LocationType { Id = 4, Name = "Warehouse" }
        );

        modelBuilder.Entity<SpaceFunction>().HasData(
            new SpaceFunction { Id = 1, Name = "Educational" },
            new SpaceFunction { Id = 2, Name = "Administrative" },
            new SpaceFunction { Id = 3, Name = "Storage" }
        );

        modelBuilder.Entity<LocationCondition>().HasData(
            new LocationCondition { Id = 1, Name = "Excelent" },
            new LocationCondition { Id = 2, Name = "Good" },
            new LocationCondition { Id = 3, Name = "Fair" },
            new LocationCondition { Id = 4, Name = "Poor" }
        );

        modelBuilder.Entity<ChargePeriodType>().HasData(
            new ChargePeriodType { Id = 1, Name = "Per Hour" },
            new ChargePeriodType { Id = 2, Name = "Per Day" },
            new ChargePeriodType { Id = 3, Name = "Per Month" },
            new ChargePeriodType { Id = 4, Name = "Per Year" }
        );
        modelBuilder.Entity<BuildingComplex>().HasData(
            new BuildingComplex { Id = 1, Name = "North Campus" },
            new BuildingComplex { Id = 2, Name = "South Industrial Park" },
            new BuildingComplex { Id = 3, Name = "City Center Plaza" }
        );

        modelBuilder.Entity<TimeZoneLookup>().HasData(
            new TimeZoneLookup { Id = 1, Name = "GST - (GMT+4) Gulf Standard Time", Offset = "+04:00" },
            new TimeZoneLookup { Id = 2, Name = "GMT - Greenwich Mean Time", Offset = "+00:00" },
            new TimeZoneLookup { Id = 3, Name = "EST - Eastern Standard Time", Offset = "-05:00" }
        );

        modelBuilder.Entity<BuildingType>().HasData(
            new BuildingType { Id = 1, Name = "Office" },
            new BuildingType { Id = 2, Name = "Warehouse" },
            new BuildingType { Id = 3, Name = "Retail" },
            new BuildingType { Id = 4, Name = "Laboratory" }
        );

        modelBuilder.Entity<BuildingClient>().HasData(
            new BuildingClient { Id = 1, Name = "Global Corp" },
            new BuildingClient { Id = 2, Name = "Local Govt" },
            new BuildingClient { Id = 3, Name = "Private Owner" }
        );

        modelBuilder.Entity<BuildingBranch>().HasData(
            new BuildingBranch { Id = 1, Name = "Dubai Main" },
            new BuildingBranch { Id = 2, Name = "London North" },
            new BuildingBranch { Id = 3, Name = "New York East" }
        );

        modelBuilder.Entity<UniversalLookup>().ToTable("universal_lookup_values");
        modelBuilder.Entity<UniversalLookup>()
            .HasIndex(u => new { u.Category, u.ModuleScope, u.Value })
            .IsUnique()
            .HasDatabaseName("UX_universal_lookup_Category_Scope_Value");

        modelBuilder.Entity<UniversalLookup>().HasData(
            new UniversalLookup { UniversalLookupId = 1, Category = "Condition", Value = "Excellent", ModuleScope = "Location", IsActive = true, SortOrder = 1, CreatedDate = DateTime.Parse("2026-02-20") },
            new UniversalLookup { UniversalLookupId = 2, Category = "Condition", Value = "Good", ModuleScope = "Location", IsActive = true, SortOrder = 2, CreatedDate = DateTime.Parse("2026-02-20") },
            new UniversalLookup { UniversalLookupId = 3, Category = "Condition", Value = "Fair", ModuleScope = "Location", IsActive = true, SortOrder = 3, CreatedDate = DateTime.Parse("2026-02-20") },
            new UniversalLookup { UniversalLookupId = 4, Category = "Condition", Value = "Poor", ModuleScope = "Location", IsActive = true, SortOrder = 4, CreatedDate = DateTime.Parse("2026-02-20") },
            new UniversalLookup { UniversalLookupId = 5, Category = "Condition", Value = "Excellent", ModuleScope = "Building", IsActive = true, SortOrder = 1, CreatedDate = DateTime.Parse("2026-02-20") },
            new UniversalLookup { UniversalLookupId = 6, Category = "Condition", Value = "Good", ModuleScope = "Building", IsActive = true, SortOrder = 2, CreatedDate = DateTime.Parse("2026-02-20") },
            new UniversalLookup { UniversalLookupId = 7, Category = "Condition", Value = "Fair", ModuleScope = "Building", IsActive = true, SortOrder = 3, CreatedDate = DateTime.Parse("2026-02-20") },
            new UniversalLookup { UniversalLookupId = 8, Category = "Condition", Value = "Poor", ModuleScope = "Building", IsActive = true, SortOrder = 4, CreatedDate = DateTime.Parse("2026-02-20") }
        );

        modelBuilder.Entity<IssueDescription>().HasData(
            new IssueDescription { Id = 1, Description = "AC Not Cooling" },
            new IssueDescription { Id = 2, Description = "Broken Window" },
            new IssueDescription { Id = 3, Description = "Leaking Pipe" },
            new IssueDescription { Id = 4, Description = "Flickering Lights" },
            new IssueDescription { Id = 5, Description = "Door Handle Loose" },
            new IssueDescription { Id = 6, Description = "Elevator Stuck" },
            new IssueDescription { Id = 7, Description = "Smell of Burning" },
            new IssueDescription { Id = 8, Description = "Water Leakage from Ceiling" },
            new IssueDescription { Id = 9, Description = "Toilet Clogged" },
            new IssueDescription { Id = 10, Description = "Power Outage in Office" },
            new IssueDescription { Id = 11, Description = "Pest Control Required" },
            new IssueDescription { Id = 12, Description = "Furniture Repair" },
            new IssueDescription { Id = 13, Description = "Painting Required" },
            new IssueDescription { Id = 14, Description = "Carpeting Torn" },
            new IssueDescription { Id = 15, Description = "Fire Alarm Beeping" },
            new IssueDescription { Id = 16, Description = "Emergency Exit Blocked" },
            new IssueDescription { Id = 17, Description = "Internet Connectivity Issue" },
            new IssueDescription { Id = 18, Description = "Printer Not Responding" },
            new IssueDescription { Id = 19, Description = "Broken Lock on Storage Room" },
            new IssueDescription { Id = 20, Description = "Spilled Liquid in Hallway" },
            new IssueDescription { Id = 21, Description = "Waste Bin Overflowing" },
            new IssueDescription { Id = 22, Description = "Vandalism/Graffiti" },
            new IssueDescription { Id = 23, Description = "Excessive Noise from HVAC" },
            new IssueDescription { Id = 24, Description = "Slippery Floor Warning Needed" },
            new IssueDescription { Id = 25, Description = "Light Bulb Needs Replacement" },
            new IssueDescription { Id = 26, Description = "Faulty Power Socket" },
            new IssueDescription { Id = 27, Description = "Broken Desk Chair" },
            new IssueDescription { Id = 28, Description = "Air Purifier Filter Replacement" },
            new IssueDescription { Id = 29, Description = "Clogged Drain in Cafeteria" },
            new IssueDescription { Id = 30, Description = "Thermostat Malfunction" },
            new IssueDescription { Id = 31, Description = "Wall Crack Inspection" },
            new IssueDescription { Id = 32, Description = "Roof Leakage After Rain" },
            new IssueDescription { Id = 33, Description = "Infestation of Ants" },
            new IssueDescription { Id = 34, Description = "Faulty Projector in Meeting Room" },
            new IssueDescription { Id = 35, Description = "Loose Electrical Wiring" },
            new IssueDescription { Id = 36, Description = "Security Camera Blind Spot" },
            new IssueDescription { Id = 37, Description = "Intercom System Not Working" },
            new IssueDescription { Id = 38, Description = "Broken Mirror in Restroom" },
            new IssueDescription { Id = 39, Description = "Hand Sanitizer Dispenser Empty" },
            new IssueDescription { Id = 40, Description = "Stair Tread Worn Out" },
            new IssueDescription { Id = 41, Description = "Automatic Door Sensor Fail" },
            new IssueDescription { Id = 42, Description = "Pantry Sink Faucet Leaking" },
            new IssueDescription { Id = 43, Description = "Damaged Partition Wall" },
            new IssueDescription { Id = 44, Description = "Broken Blind/Shade" },
            new IssueDescription { Id = 45, Description = "Cooler Water Supply Issue" },
            new IssueDescription { Id = 46, Description = "Gym Equipment Malfunction" },
            new IssueDescription { Id = 47, Description = "Parking Lot Light Out" },
            new IssueDescription { Id = 48, Description = "Landscape Sprinkler Broken" },
            new IssueDescription { Id = 49, Description = "Main Entry Gate Jammed" },
            new IssueDescription { Id = 50, Description = "External Wall Paint Peeling" }
        );

        // Hierarchical Location Structure Configuration
        modelBuilder.Entity<Floor>()
            .HasOne(f => f.Building)
            .WithMany(b => b.Floors)
            .HasForeignKey(f => f.BuildingId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Floor>()
            .HasIndex(f => f.FloorCode)
            .IsUnique()
            .HasDatabaseName("UX_Floors_FloorCode");

        modelBuilder.Entity<Floor>()
            .Property(f => f.FloorCode)
            .IsRequired()
            .HasMaxLength(300);

        modelBuilder.Entity<Floor>()
            .HasIndex(f => f.BuildingId)
            .HasDatabaseName("IX_Floors_BuildingId");

        modelBuilder.Entity<Room>().ToTable("Rooms")
            .HasOne(r => r.Floor)
            .WithMany(f => f.Rooms)
            .HasForeignKey(r => r.FloorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Room>()
            .HasIndex(r => r.RoomCode)
            .IsUnique()
            .HasDatabaseName("UX_Rooms_RoomCode");

        modelBuilder.Entity<Room>()
            .Property(r => r.RoomCode)
            .IsRequired()
            .HasMaxLength(400);

        modelBuilder.Entity<Room>()
            .HasIndex(r => r.FloorId)
            .HasDatabaseName("IX_Rooms_FloorId");

        modelBuilder.Entity<Asset>().ToTable("Assets")
            .HasOne(a => a.Room)
            .WithMany(r => r.Assets)
            .HasForeignKey(a => a.RoomId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Asset>()
            .HasIndex(a => a.RoomId)
            .HasDatabaseName("IX_Assets_RoomId");

        modelBuilder.Entity<Asset>()
            .HasIndex(a => a.AssetCode)
            .IsUnique()
            .HasDatabaseName("UX_Assets_AssetCode");

        modelBuilder.Entity<Asset>()
            .Property(a => a.AssetCode)
            .IsRequired()
            .HasMaxLength(500);

        // WorkOrder hierarchical location relationships
        modelBuilder.Entity<WorkOrder>()
            .HasOne(w => w.Floor)
            .WithMany()
            .HasForeignKey(w => w.FloorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkOrder>()
            .HasOne(w => w.Room)
            .WithMany()
            .HasForeignKey(w => w.RoomId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkOrder>()
            .HasOne(w => w.Asset)
            .WithMany()
            .HasForeignKey(w => w.AssetId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Job Planning Configurations
        modelBuilder.Entity<JobPlan>()
            .HasIndex(j => new { j.AssetId, j.Frequency })
            .IsUnique();

        modelBuilder.Entity<JobPlanStep>()
            .HasIndex(s => new { s.JobPlanId, s.StepNumber })
            .IsUnique();

        // ══════════════════════════════════════════════════════════════════════
        // PEOPLE MANAGEMENT SYSTEM CONFIGURATION
        // ══════════════════════════════════════════════════════════════════════

        // Person Configuration
        modelBuilder.Entity<Person>().ToTable("People");
        modelBuilder.Entity<Person>()
            .HasIndex(p => p.PersonCode)
            .IsUnique()
            .HasDatabaseName("UX_People_PersonCode");
        modelBuilder.Entity<Person>()
            .HasIndex(p => p.Email)
            .HasDatabaseName("IX_People_Email");

        // PersonRole Configuration
        modelBuilder.Entity<PersonRole>().ToTable("PersonRoles");
        modelBuilder.Entity<PersonRole>()
            .HasIndex(pr => new { pr.PersonId, pr.RoleType })
            .IsUnique()
            .HasDatabaseName("UX_PersonRoles_PersonId_RoleType");
        modelBuilder.Entity<PersonRole>()
            .HasOne(pr => pr.Person)
            .WithMany(p => p.PersonRoles)
            .HasForeignKey(pr => pr.PersonId)
            .OnDelete(DeleteBehavior.Cascade);

        // EmployeeRole Configuration
        modelBuilder.Entity<EmployeeRole>().ToTable("EmployeeRoles");
        modelBuilder.Entity<EmployeeRole>()
            .HasIndex(er => er.Name)
            .IsUnique()
            .HasDatabaseName("UX_EmployeeRoles_Name");

        // Trade Configuration
        modelBuilder.Entity<Trade>().ToTable("Trades");
        modelBuilder.Entity<Trade>()
            .HasIndex(t => t.Name)
            .IsUnique()
            .HasDatabaseName("UX_Trades_Name");

        // EmployeeDetails Configuration
        modelBuilder.Entity<EmployeeDetails>().ToTable("EmployeeDetails");
        modelBuilder.Entity<EmployeeDetails>()
            .HasIndex(ed => ed.PersonId)
            .IsUnique()
            .HasDatabaseName("UX_EmployeeDetails_PersonId");
        modelBuilder.Entity<EmployeeDetails>()
            .HasIndex(ed => ed.EmployeeCode)
            .IsUnique()
            .HasDatabaseName("UX_EmployeeDetails_EmployeeCode");
        modelBuilder.Entity<EmployeeDetails>()
            .HasOne(ed => ed.Person)
            .WithOne(p => p.EmployeeDetails)
            .HasForeignKey<EmployeeDetails>(ed => ed.PersonId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<EmployeeDetails>()
            .HasOne(ed => ed.EmployeeRole)
            .WithMany(er => er.EmployeeDetails)
            .HasForeignKey(ed => ed.EmployeeRoleId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<EmployeeDetails>()
            .HasOne(ed => ed.Trade)
            .WithMany(t => t.EmployeeDetails)
            .HasForeignKey(ed => ed.TradeId)
            .OnDelete(DeleteBehavior.Restrict);

        // CustomerDetails Configuration
        modelBuilder.Entity<CustomerDetails>().ToTable("CustomerDetails");
        modelBuilder.Entity<CustomerDetails>()
            .HasIndex(cd => cd.PersonId)
            .IsUnique()
            .HasDatabaseName("UX_CustomerDetails_PersonId");
        modelBuilder.Entity<CustomerDetails>()
            .HasIndex(cd => cd.CustomerCode)
            .IsUnique()
            .HasDatabaseName("UX_CustomerDetails_CustomerCode");
        modelBuilder.Entity<CustomerDetails>()
            .HasOne(cd => cd.Person)
            .WithOne(p => p.CustomerDetails)
            .HasForeignKey<CustomerDetails>(cd => cd.PersonId)
            .OnDelete(DeleteBehavior.Cascade);

        // VendorDetails Configuration
        modelBuilder.Entity<VendorDetails>().ToTable("VendorDetails");
        modelBuilder.Entity<VendorDetails>()
            .HasIndex(vd => vd.PersonId)
            .IsUnique()
            .HasDatabaseName("UX_VendorDetails_PersonId");
        modelBuilder.Entity<VendorDetails>()
            .HasIndex(vd => vd.VendorCode)
            .IsUnique()
            .HasDatabaseName("UX_VendorDetails_VendorCode");
        modelBuilder.Entity<VendorDetails>()
            .HasOne(vd => vd.Person)
            .WithOne(p => p.VendorDetails)
            .HasForeignKey<VendorDetails>(vd => vd.PersonId)
            .OnDelete(DeleteBehavior.Cascade);

        // ====================================================
        // PEOPLE MANAGEMENT INTEGRATION WITH EXISTING USER ACCOUNTS
        // ====================================================
        // UserAccount already configured at line 178 with .ToTable("user_accounts")
        // Add PersonId relationship for People Management integration
        modelBuilder.Entity<UserAccount>()
            .HasOne(ua => ua.Person)
            .WithOne(p => p.UserAccount)
            .HasForeignKey<UserAccount>(ua => ua.PersonId)
            .OnDelete(DeleteBehavior.SetNull); // Don't cascade delete - preserve user accounts

        modelBuilder.Entity<UserAccount>()
            .HasIndex(ua => ua.PersonId)
            .IsUnique()
            .HasDatabaseName("UX_user_accounts_PersonId");

        // Seed Master Data for People Management
        modelBuilder.Entity<EmployeeRole>().HasData(
            new EmployeeRole { EmployeeRoleId = 1, Name = "Admin" },
            new EmployeeRole { EmployeeRoleId = 2, Name = "Technician" },
            new EmployeeRole { EmployeeRoleId = 3, Name = "Manager" }
        );

        modelBuilder.Entity<Trade>().HasData(
            new Trade { TradeId = 1, Name = "Plumber" },
            new Trade { TradeId = 2, Name = "Electrician" },
            new Trade { TradeId = 3, Name = "HVAC" }
        );
    }
}