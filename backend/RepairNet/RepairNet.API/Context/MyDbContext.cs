using Microsoft.EntityFrameworkCore;
using RepairNet.API.ENUMS;
using RepairNet.API.Models;
using RepairNet.API.Security;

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
         public DbSet<Notification> Notification => Set<Notification>();
         public DbSet<RepairRating> RepairRating => Set<RepairRating>();
         public DbSet<RequestStatusHistory> RequestStatusHistory => Set<RequestStatusHistory>();

        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { 
        
            
        
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasOne(u => u.DefaultBuilding)
                .WithMany()
                .HasForeignKey(u => u.DefaultBuildingId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Unit>()
                .HasOne(u => u.Occupant)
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
                .HasOne(r => r.Building)
                .WithMany()
                .HasForeignKey(r => r.BuildingId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MaintenanceRequest>()
                .HasOne(r => r.CreatedBy)
                .WithMany()
                .HasForeignKey(r => r.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Attachment>()
                .HasOne(a => a.Request)
                .WithMany()
                .HasForeignKey(a => a.RequestId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Attachment>()
                .HasOne(a => a.Comment)
                .WithMany()
                .HasForeignKey(a => a.CommentId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Attachment>()
                .HasOne(a => a.UploadedBy)
                .WithMany()
                .HasForeignKey(a => a.UploadedById)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ContractorWorker>()
                .HasIndex(w => w.UserId)
                .IsUnique();

            modelBuilder.Entity<ContractorWorker>()
                .HasOne(w => w.User)
                .WithMany()
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RequestAssignemnt>()
                .HasOne(a => a.Request)
                .WithMany()
                .HasForeignKey(a => a.RequestId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RequestAssignemnt>()
                .HasOne(a => a.Contractor)
                .WithMany()
                .HasForeignKey(a => a.ContractorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RequestAssignemnt>()
                .HasOne(a => a.Worker)
                .WithMany()
                .HasForeignKey(a => a.WorkerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RequestAssignemnt>()
                .HasIndex(a => new { a.RequestId, a.IsActive })
                .IsUnique()
                .HasFilter("[IsActive] = 1");
            modelBuilder.Entity<RequestAssignemnt>().Property(a => a.RowVersion).IsRowVersion();

            modelBuilder.Entity<WorkOrder>()
                .HasOne(w => w.Assignment)
                .WithOne()
                .HasForeignKey<WorkOrder>(w => w.AssignmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MaterialUsed>()
                .HasOne(m => m.WorkOrder)
                .WithMany()
                .HasForeignKey(m => m.WorkOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MaterialUsed>().Property(m => m.Quantity).HasPrecision(18, 3);
            modelBuilder.Entity<MaterialUsed>().Property(m => m.UnitPrice).HasPrecision(18, 2);
            modelBuilder.Entity<MaterialUsed>().Property(m => m.TotalPrice).HasPrecision(18, 2);
            modelBuilder.Entity<WorkOrder>().Property(w => w.TotalCost).HasPrecision(18, 2);
            modelBuilder.Entity<MaterialUsed>().ToTable(t =>
            {
                t.HasCheckConstraint("CK_MaterialUsed_Quantity", "[Quantity] > 0");
                t.HasCheckConstraint("CK_MaterialUsed_UnitPrice", "[UnitPrice] IS NULL OR [UnitPrice] >= 0");
            });
            modelBuilder.Entity<WorkOrder>().ToTable(t => t.HasCheckConstraint("CK_WorkOrder_ActualDates", "[ActualEnd] IS NULL OR [ActualStart] IS NULL OR [ActualEnd] >= [ActualStart]"));

            modelBuilder.Entity<RepairRating>()
                .HasIndex(r => r.RequestId)
                .IsUnique();
            modelBuilder.Entity<RepairRating>().ToTable(t => t.HasCheckConstraint("CK_RepairRating_Score", "[Score] BETWEEN 1 AND 5"));

            modelBuilder.Entity<RequestStatusHistory>()
                .HasOne(h => h.PreviousStatus)
                .WithMany()
                .HasForeignKey(h => h.PreviousStatusId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<RequestStatusHistory>()
                .HasOne(h => h.NewStatus)
                .WithMany()
                .HasForeignKey(h => h.NewStatusId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Notification>()
                .HasIndex(n => new { n.RecipientId, n.IsRead, n.CreatedAt });

            modelBuilder.Entity<User>().Property(u => u.FirstName).HasMaxLength(80);
            modelBuilder.Entity<User>().Property(u => u.LastName).HasMaxLength(80);
            modelBuilder.Entity<User>().Property(u => u.Email).HasMaxLength(254).UseCollation("SQL_Latin1_General_CP1_CI_AS");
            modelBuilder.Entity<User>().Property(u => u.PhoneNumber).HasMaxLength(30);
            modelBuilder.Entity<MaintenanceRequest>().Property(r => r.Title).HasMaxLength(160);
            modelBuilder.Entity<MaintenanceRequest>().Property(r => r.Description).HasMaxLength(4000);
            modelBuilder.Entity<MaintenanceRequest>().Property(r => r.CommonAreaLocation).HasMaxLength(160);
            modelBuilder.Entity<MaintenanceRequest>().Property(r => r.RowVersion).IsRowVersion();
            modelBuilder.Entity<Comment>().Property(c => c.Text).HasMaxLength(2000);
            modelBuilder.Entity<RepairRating>().Property(r => r.Feedback).HasMaxLength(2000);
            modelBuilder.Entity<Attachment>().Property(a => a.Purpose).HasMaxLength(30);
            modelBuilder.Entity<Attachment>().Property(a => a.StorageName).HasMaxLength(100);
            modelBuilder.Entity<Attachment>().Property(a => a.OriginalName).HasMaxLength(255);
            modelBuilder.Entity<Attachment>().Property(a => a.ContentType).HasMaxLength(100);
            modelBuilder.Entity<Notification>().Property(n => n.Type).HasMaxLength(80);
            modelBuilder.Entity<Notification>().Property(n => n.Title).HasMaxLength(160);
            modelBuilder.Entity<Notification>().Property(n => n.Message).HasMaxLength(500);
            modelBuilder.Entity<ContractorWorker>().Property(w => w.Specialization).HasMaxLength(160);
            modelBuilder.Entity<MaterialUsed>().Property(m => m.Name).HasMaxLength(160);
            modelBuilder.Entity<MaterialUsed>().Property(m => m.Unit).HasMaxLength(30);
            modelBuilder.Entity<WorkOrder>().Property(w => w.Description).HasMaxLength(4000);
            modelBuilder.Entity<WorkOrder>().Property(w => w.ContractorNotes).HasMaxLength(4000);
            modelBuilder.Entity<WorkOrder>().Property(w => w.Status).HasMaxLength(30);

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
                new Role { RoleId = RoleNames.ManagerId, Name = RoleNames.Manager },
                new Role { RoleId = RoleNames.TenantId, Name = RoleNames.Tenant },
                new Role { RoleId = RoleNames.ContractorId, Name = RoleNames.Contractor },
                new Role { RoleId = RoleNames.AdministratorId, Name = RoleNames.Administrator }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    FirstName = "Default",
                    LastName = "Manager",
                    Email = "manager@repairnet.local",
                    PasswordHash = "SEED_PLACEHOLDER_HASH",
                    PhoneNumber = null,
                    ProfileImagePath = null,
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
                new Unit { Id = 3, UnitNumber = 201, Floor = 2, Area = 75.0m, BuildingId = 2, OwnerId = 1, OccupantId = 1 },
                new Unit { Id = 4, UnitNumber = 103, Floor = 1, Area = 58.0m, BuildingId = 1, OwnerId = 1, OccupantId = null }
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
