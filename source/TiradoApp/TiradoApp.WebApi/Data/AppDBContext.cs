using Microsoft.EntityFrameworkCore;
using System.Data;
using TiradoApp.WebApi.Entities;

namespace TiradoApp.WebApi.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        // Fixed GUID for the default "User" role
        // Fixed GUIDs for seeded records
        public static readonly Guid DefaultUserRoleId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        public static readonly Guid AdminRoleId = Guid.Parse("33333333-3333-3333-3333-333333333333");
        public static readonly Guid DefaultUserId = Guid.Parse("22222222-2222-2222-2222-222222222222");

        public DbSet<UsersEntity> UsersEntity => Set<UsersEntity>();
        public DbSet<RolesEntity> RolesEntity => Set<RolesEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Roles table
            modelBuilder.Entity<RolesEntity>(entity =>
            {
                entity.ToTable("Roles");
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Id).ValueGeneratedOnAdd();

                entity.Property(r => r.Name)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.HasIndex(r => r.Name)
                      .IsUnique();


                // Seed default "User" role
                entity.HasData(new RolesEntity
                {
                    Id = DefaultUserRoleId,
                    Name = "User"
                }, new RolesEntity
                {
                    Id = AdminRoleId,
                    Name = "Admin"
                });
            });

            // Configure Users table
            modelBuilder.Entity<UsersEntity>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Id).ValueGeneratedOnAdd();

                entity.Property(u => u.Email)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.HasIndex(u => u.Email)
                      .IsUnique();

                entity.Property(u => u.PasswordHash)
                      .IsRequired()
                      .HasMaxLength(255);

                entity.Property(u => u.IsTwoFactorEnabled)
                      .HasDefaultValue(true);

                entity.Property(u => u.TwoFactorCode)
                      .HasMaxLength(6);

                // Configure Foreign Key relationship to Roles
                entity.Property(u => u.RoleId)
                      .HasDefaultValue(DefaultUserRoleId);

                entity.HasOne(u => u.Role)
                      .WithMany(r => r.UsersEntity)
                      .HasForeignKey(u => u.RoleId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Seed default User (Username: "testuser", Password: "Password123!")
                entity.HasData(new UsersEntity
                {
                    Id = DefaultUserId,
                    Email = "richie@tiradointeractive.com",
                    PasswordHash = "$2a$11$rBn0i8q/7kG5H1/m0L9f.eN0xW3uQ7z8p6K5j4H3g2F1d0S9a8B7C",
                    RoleId = DefaultUserRoleId,
                    IsTwoFactorEnabled = true
                });
            });
        }
    }
}
