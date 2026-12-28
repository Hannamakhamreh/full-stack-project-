using Microsoft.EntityFrameworkCore;
using TaskManagement.API.Models;

namespace TaskManagement.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Lookup> Lookups => Set<Lookup>();
    public DbSet<Models.Task> Tasks => Set<Models.Task>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(u => u.Id);

            entity.Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(u => u.HashedPassword)
                .IsRequired();

            entity.HasIndex(u => u.Username).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();
        });

        // Lookup configuration
        modelBuilder.Entity<Lookup>(entity =>
        {
            entity.ToTable("Lookups");
            entity.HasKey(l => l.Id);

            entity.Property(l => l.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(l => new { l.MajorCode, l.MinorCode }).IsUnique();

            // Seed Task Status lookup values
            entity.HasData(
                new Lookup { Id = 1, MajorCode = 1, MinorCode = 0, Name = "Task Status" },
                new Lookup { Id = 2, MajorCode = 1, MinorCode = 1, Name = "Initiated" },
                new Lookup { Id = 3, MajorCode = 1, MinorCode = 2, Name = "In Progress" },
                new Lookup { Id = 4, MajorCode = 1, MinorCode = 3, Name = "Completed" },
                new Lookup { Id = 5, MajorCode = 1, MinorCode = 4, Name = "Cancelled" }
            );
        });

        // Task configuration
        modelBuilder.Entity<Models.Task>(entity =>
        {
            entity.ToTable("Tasks");
            entity.HasKey(t => t.Id);

            entity.Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(t => t.Description)
                .HasMaxLength(1000);

            entity.Property(t => t.FromDate).IsRequired();
            entity.Property(t => t.ToDate).IsRequired();

            entity.HasOne(t => t.Status)
                .WithMany(l => l.Tasks)
                .HasForeignKey(t => t.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(t => t.User)
                .WithMany(u => u.Tasks)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
