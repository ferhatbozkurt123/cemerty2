using CemeteryManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CemeteryManagementAPI.Data;

public class CemeteryDbContext : DbContext
{
    public CemeteryDbContext(DbContextOptions<CemeteryDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Plot> Plots { get; set; }
    public DbSet<Sale> Sales { get; set; }
    public DbSet<Burial> Burials { get; set; }
    public DbSet<MaintenanceTask> MaintenanceTasks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserID);
            entity.HasIndex(e => e.TCKN).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.TCKN).HasMaxLength(11).IsRequired();
            entity.Property(e => e.FullName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(100).IsRequired();
            entity.Property(e => e.PasswordHash).HasColumnType("NVARCHAR(MAX)").IsRequired();
            entity.Property(e => e.UserRole)
                .HasMaxLength(20)
                .HasConversion(
                    v => v.ToString(),
                    v => (UserRole)Enum.Parse(typeof(UserRole), v))
                .IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
        });

        // Plot configuration
        modelBuilder.Entity<Plot>(entity =>
        {
            entity.HasKey(e => e.PlotID);
            entity.Property(e => e.BlockNumber).HasMaxLength(50).IsRequired();
            entity.Property(e => e.ParcelNumber).HasMaxLength(50).IsRequired();
            entity.Property(e => e.PlotType)
                .HasMaxLength(50)
                .HasConversion(
                    v => v == PlotType.MultiCapacity ? "Multi-Capacity" : v.ToString(),
                    v => v == "Multi-Capacity" ? PlotType.MultiCapacity : (PlotType)Enum.Parse(typeof(PlotType), v))
                .IsRequired();
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasConversion(
                    v => v.ToString(),
                    v => (PlotStatus)Enum.Parse(typeof(PlotStatus), v))
                .HasDefaultValue(PlotStatus.Available)
                .IsRequired();
            entity.Property(e => e.Capacity).HasDefaultValue(1).IsRequired();
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)").HasDefaultValue(0.00m).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
        });

        // Sale configuration
        modelBuilder.Entity<Sale>(entity =>
        {
            entity.HasKey(e => e.SaleID);
            entity.HasIndex(e => e.PlotID).IsUnique(); // UC_Plot_Sold constraint
            entity.Property(e => e.PlotID).IsRequired();
            entity.Property(e => e.BuyerID).IsRequired();
            entity.Property(e => e.SaleDate).IsRequired();
            entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.ContractPath).HasColumnType("NVARCHAR(MAX)");

            entity.HasOne(e => e.Plot)
                .WithMany(p => p.Sales)
                .HasForeignKey(e => e.PlotID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Buyer)
                .WithMany(u => u.Sales)
                .HasForeignKey(e => e.BuyerID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Burial configuration
        modelBuilder.Entity<Burial>(entity =>
        {
            entity.HasKey(e => e.BurialID);
            entity.Property(e => e.PlotID).IsRequired();
            entity.Property(e => e.TCKN).HasMaxLength(11).IsRequired();
            entity.Property(e => e.FullName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.DateOfBirth).HasColumnType("DATE").IsRequired();
            entity.Property(e => e.DateOfDeath).HasColumnType("DATE").IsRequired();
            entity.Property(e => e.BurialDate).IsRequired();
            entity.Property(e => e.DocumentPath).HasColumnType("NVARCHAR(MAX)");

            entity.HasOne(e => e.Plot)
                .WithMany(p => p.Burials)
                .HasForeignKey(e => e.PlotID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.NextOfKin)
                .WithMany(u => u.BurialsAsNextOfKin)
                .HasForeignKey(e => e.NextOfKinID)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // MaintenanceTask configuration
        modelBuilder.Entity<MaintenanceTask>(entity =>
        {
            entity.HasKey(e => e.TaskID);
            entity.Property(e => e.PlotID).IsRequired();
            entity.Property(e => e.RequesterID).IsRequired();
            entity.Property(e => e.ServiceType)
                .HasMaxLength(50)
                .HasConversion(
                    v => v.ToString(),
                    v => (ServiceType)Enum.Parse(typeof(ServiceType), v))
                .IsRequired();
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasConversion(
                    v => v.ToString(),
                    v => (Models.TaskStatus)Enum.Parse(typeof(Models.TaskStatus), v))
                .HasDefaultValue(Models.TaskStatus.Pending)
                .IsRequired();
            entity.Property(e => e.Description).HasColumnType("NVARCHAR(MAX)");
            entity.Property(e => e.RequestDate).IsRequired();
            entity.Property(e => e.IsSubscription).HasDefaultValue(false).IsRequired();

            entity.HasOne(e => e.Plot)
                .WithMany(p => p.MaintenanceTasks)
                .HasForeignKey(e => e.PlotID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Requester)
                .WithMany(u => u.MaintenanceTasksAsRequester)
                .HasForeignKey(e => e.RequesterID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.AssignedPersonnel)
                .WithMany(u => u.MaintenanceTasksAsAssigned)
                .HasForeignKey(e => e.AssignedPersonnelID)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}

