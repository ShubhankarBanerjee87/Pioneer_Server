using Microsoft.EntityFrameworkCore;
using Pioneer.Domain.Entities;

namespace Pioneer.Infrastructure.Data
{
    public class PioneerDbContext(DbContextOptions<PioneerDbContext> options) : DbContext(options)
    {
        public DbSet<Domain.Entities.User> Users { get; set; } = null!;
        public DbSet<Domain.Entities.UserDetail> UserDetails { get; set; } = null!;
        public DbSet<Domain.Entities.UserLoginProvider> UserLoginProviders { get; set; } = null!;
        public DbSet<Domain.Entities.Organization> Organizations { get; set; } = null!;
        public DbSet<Domain.Entities.Role> MasterRoles { get; set; } = null!;
        public DbSet<Domain.Entities.UserOrganizationRole> UserOrganizationRoles { get; set; } = null!;
        public DbSet<Domain.Entities.OtpVerification> OtpVerifications { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // User Email Unique
            builder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // UserDetail 1-to-1
            builder.Entity<User>()
                .HasOne(u => u.Detail)
                .WithOne(d => d.User)
                .HasForeignKey<UserDetail>(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // UserOrganizationRole Relationships
            builder.Entity<UserOrganizationRole>()
                .HasOne(uor => uor.User)
                .WithMany(u => u.OrganizationRoles)
                .HasForeignKey(uor => uor.UserId);

            builder.Entity<UserOrganizationRole>()
                .HasIndex(uor => new { uor.UserId, uor.OrganizationId, uor.RoleId })
                .IsUnique();

            builder.Entity<UserOrganizationRole>()
                .HasOne(uor => uor.Organization)
                .WithMany(o => o.Members)
                .HasForeignKey(uor => uor.OrganizationId);

            builder.Entity<UserOrganizationRole>()
                .HasOne(uor => uor.Role)
                .WithMany()
                .HasForeignKey(uor => uor.RoleId);

            builder.Entity<OtpVerification>()
                .HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
