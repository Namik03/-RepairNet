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

            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.NoAction;
            }
        }


    }
}
