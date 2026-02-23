using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ServiceCenterManagement.Entities;
using System;

namespace ServiceCenterManagement.Data
{
    public class ServiceHubDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        public ServiceHubDbContext(DbContextOptions<ServiceHubDbContext> options) : base(options) { }

        public DbSet<CustomerProfile> CustomerProfiles { get; set; }
        public DbSet<ServiceCentreProfile> ServiceCentreProfiles { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }
        public DbSet<Bill> Bills { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Dispute> Disputes { get; set; }
        public DbSet<GlobalSettings> GlobalSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<CustomerProfile>()
                .HasOne(cp => cp.ApplicationUser)
                .WithOne(au => au.CustomerProfile)
                .HasForeignKey<CustomerProfile>(cp => cp.ApplicationUserId)
                .IsRequired();

            builder.Entity<ServiceCentreProfile>()
                .HasOne(scp => scp.ApplicationUser)
                .WithOne(au => au.ServiceCentreProfile)
                .HasForeignKey<ServiceCentreProfile>(scp => scp.ApplicationUserId)
                .IsRequired();

            builder.Entity<ServiceRequest>()
                .HasOne(sr => sr.Customer)
                .WithMany(c => c.ServiceRequests)
                .HasForeignKey(sr => sr.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ServiceRequest>()
                .HasOne(sr => sr.ServiceCentre)
                .WithMany(sc => sc.ServiceRequests)
                .HasForeignKey(sr => sr.ServiceCentreId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Bill>()
                .HasOne(b => b.ServiceRequest)
                .WithOne(sr => sr.Bill)
                .HasForeignKey<Bill>(b => b.ServiceRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ServiceCentreProfile>()
                .Property(scp => scp.Rating)
                .HasPrecision(3, 2);

            builder.Entity<ServiceCentreProfile>()
                .Property(scp => scp.CommissionRate)
                .HasPrecision(5, 2);

            builder.Entity<Bill>()
                .Property(b => b.ServiceCharges)
                .HasPrecision(18, 2);

            builder.Entity<Bill>()
                .Property(b => b.AccessoriesTotal)
                .HasPrecision(18, 2);

            builder.Entity<Bill>()
                .Property(b => b.GrandTotal)
                .HasPrecision(18, 2);

            builder.Entity<RefreshToken>()
                .HasOne(rt => rt.ApplicationUser)
                .WithMany(au => au.RefreshTokens)
                .HasForeignKey(rt => rt.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Review>()
                .HasOne(r => r.ServiceRequest)
                .WithOne(sr => sr.Review)
                .HasForeignKey<Review>(r => r.ServiceRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Review>()
                .HasOne(r => r.Customer)
                .WithMany(c => c.Reviews)
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Review>()
                .HasOne(r => r.ServiceCentre)
                .WithMany(sc => sc.Reviews)
                .HasForeignKey(r => r.ServiceCentreId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Dispute>()
                .HasOne(d => d.ServiceRequest)
                .WithOne(sr => sr.Dispute)
                .HasForeignKey<Dispute>(d => d.ServiceRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Dispute>()
                .HasOne(d => d.RaisedByCustomer)
                .WithMany(c => c.Disputes)
                .HasForeignKey(d => d.RaisedByCustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<GlobalSettings>()
                .HasIndex(gs => gs.Key)
                .IsUnique();
        }
    }
}
