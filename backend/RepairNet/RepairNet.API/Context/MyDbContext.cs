using Microsoft.EntityFrameworkCore;
using RepairNet.API.ENUMS;
using RepairNet.API.Models;

namespace RepairNet.API.Context
{
    public class MyDbContext: DbContext
    {

         public DbSet<User> User => Set<User>();
         public DbSet<Unit> Unit => Set<Unit>();
         public DbSet<Role> Role => Set<Role>();
         public DbSet<WorkOrder> WorkOrder => Set<WorkOrder>();
         public DbSet<RequestStatus> RequestStatus => Set<RequestStatus>();
         public DbSet<RequestAssignemnt> RequestAssignemnt => Set<RequestAssignemnt>();
         public DbSet<Priority> Priority => Set<Priority>();
         public DbSet<MaterialUsed> MaterialUsed => Set<MaterialUsed>();
         public DbSet<MaintenanceRequest> MaintenanceRequest => Set<MaintenanceRequest>();
         public DbSet<IssueType> IssueType => Set<IssueType>();
         public DbSet<ContractorWorker> ContractorWorker => Set<ContractorWorker>();
         public DbSet<Contractor> Contractor => Set<Contractor>();
         public DbSet<Comment> Comment => Set<Comment>();
         public DbSet<Building> Building => Set<Building>();
         public DbSet<Attachment> Attachment => Set<Attachment>();
         public DbSet<ActivityLog> ActivityLog => Set<ActivityLog>();

        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { 
        
            
        
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Unit>()
                .HasOne(u => u.Ocupant)
                .WithMany()
                .HasForeignKey(u => u.OccupantId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Unit>()
                .HasOne(u => u.Owner)
                .WithMany()
                .HasForeignKey(u => u.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MaintenanceRequest>()
                .HasOne(r => r.Unit)
                .WithMany()
                .HasForeignKey(r => r.UnitId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MaintenanceRequest>()
                .HasOne(r => r.CreatedBy)
                .WithMany()
                .HasForeignKey(r => r.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Request)
                .WithMany()
                .HasForeignKey(c => c.RequestId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Author)
                .WithMany()
                .HasForeignKey(c => c.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RequestStatus>().HasData(
                Enum.GetValues(typeof(RequestsStatusENUM))
                .Cast<RequestsStatusENUM>()
                .Select(equals => new RequestStatus
                {
                    Id = (int)equals,
                    Name = equals.ToString(),
                    Order = (int)equals
                })
                );

            var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, Name = "Manager" },
                new Role { RoleId = 2, Name = "Tenant" }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    FirstName = "Default",
                    LastName = "Manager",
                    Email = "manager@repairnet.local",
                    PasswordHash = "SEED_PLACEHOLDER_HASH",
                    PhoneNumber = 0,
                    ProfilImagePath = 0,
                    Status = true,
                    CreatedAt = seedDate,
                    RoleId = 1,
                    DefaultBuildingId = 1
                }
            );

            modelBuilder.Entity<Building>().HasData(
                new Building { Id = 1, Name = "Sunset Apartments", Address = "123 Main St", City = "Springfield", ZipCode = 10001, ManagerId = 1, YearBuilt = seedDate, CreatedAt = seedDate },
                new Building { Id = 2, Name = "Maple Court", Address = "45 Oak Ave", City = "Springfield", ZipCode = 10002, ManagerId = 1, YearBuilt = seedDate, CreatedAt = seedDate }
            );

            modelBuilder.Entity<Unit>().HasData(
                new Unit { Id = 1, UnitNumber = 101, Floor = 1, Area = 55.5m, BuildingId = 1, OwnerId = 1, OccupantId = 1 },
                new Unit { Id = 2, UnitNumber = 102, Floor = 1, Area = 60.0m, BuildingId = 1, OwnerId = 1, OccupantId = 1 },
                new Unit { Id = 3, UnitNumber = 201, Floor = 2, Area = 75.0m, BuildingId = 2, OwnerId = 1, OccupantId = 1 }
            );

            modelBuilder.Entity<IssueType>().HasData(
                new IssueType { Id = 1, Name = "Plumbing", Description = "Water, pipes and leaks" },
                new IssueType { Id = 2, Name = "Electrical", Description = "Wiring, outlets and lighting" },
                new IssueType { Id = 3, Name = "HVAC", Description = "Heating and cooling" },
                new IssueType { Id = 4, Name = "General", Description = "General maintenance" }
            );

            modelBuilder.Entity<Priority>().HasData(
                new Priority { Id = 1, Name = "Low", SortOrder = 1, Color = "#6c757d" },
                new Priority { Id = 2, Name = "Medium", SortOrder = 2, Color = "#ffc107" },
                new Priority { Id = 3, Name = "High", SortOrder = 3, Color = "#dc3545" }
            );

            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.NoAction;
            }
        }


    }
}
