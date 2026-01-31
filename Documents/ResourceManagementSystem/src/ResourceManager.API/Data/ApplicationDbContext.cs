using Microsoft.EntityFrameworkCore;
using ResourceManager.Core.Models;

namespace ResourceManager.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Resource> Resources { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unikalna kolumna Email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Relacja Resource -> User
            modelBuilder.Entity<Resource>()
                .HasOne(r => r.AssignedToUser)
                .WithMany()
                .HasForeignKey(r => r.AssignedToUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Seed data - przykładowe dane
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@resourcemanager.pl",
                    PasswordHash = "admin123", // W prawdziwej aplikacji użyj hashing!
                    Role = "Admin",
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    Id = 2,
                    Username = "manager",
                    Email = "manager@resourcemanager.pl",
                    PasswordHash = "manager123",
                    Role = "Manager",
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    Id = 3,
                    Username = "user",
                    Email = "user@resourcemanager.pl",
                    PasswordHash = "user123",
                    Role = "User",
                    CreatedAt = DateTime.UtcNow
                }
            );

            modelBuilder.Entity<Resource>().HasData(
                new Resource
                {
                    Id = 1,
                    Name = "Laptop Dell XPS 15",
                    Type = "Equipment",
                    Description = "Laptop dla programistów",
                    IsAvailable = true,
                    LastModified = DateTime.UtcNow
                },
                new Resource
                {
                    Id = 2,
                    Name = "Sala konferencyjna A",
                    Type = "Room",
                    Description = "Sala na 10 osób z projektorem",
                    IsAvailable = true,
                    LastModified = DateTime.UtcNow
                },
                new Resource
                {
                    Id = 3,
                    Name = "Projekt Alpha - Dokumentacja",
                    Type = "ProjectData",
                    Description = "Dokumentacja techniczna projektu Alpha",
                    IsAvailable = true,
                    AssignedToUserId = 2,
                    LastModified = DateTime.UtcNow
                }
            );
        }
    }
}
