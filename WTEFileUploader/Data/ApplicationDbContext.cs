using Microsoft.EntityFrameworkCore;
using WTEFileUploader.Data.Models;

namespace WTEFileUploader.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Upload> Uploads { get; set; }
    public DbSet<ClientDomain> ClientDomains { get; set; }
    public DbSet<Admin> Admins { get; set; }
    public DbSet<AdminLoginToken> AdminLoginTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Upload -> ClientDomain relationship
        modelBuilder.Entity<Upload>()
            .HasOne(u => u.ClientDomain)
            .WithMany(d => d.Uploads)
            .HasForeignKey(u => u.DomainID)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure unique constraint on ClientDomains.DomainName
        modelBuilder.Entity<ClientDomain>()
            .HasIndex(d => d.DomainName)
            .IsUnique();

        // Configure unique constraint on Admins.Email
        modelBuilder.Entity<Admin>()
            .HasIndex(a => a.Email)
            .IsUnique();

        // Configure indexes on Uploads table
        modelBuilder.Entity<Upload>()
            .HasIndex(u => u.Email);

        modelBuilder.Entity<Upload>()
            .HasIndex(u => u.DomainID);

        modelBuilder.Entity<Upload>()
            .HasIndex(u => u.UploadDate)
            .IsDescending();

        // Configure indexes on AdminLoginTokens table
        modelBuilder.Entity<AdminLoginToken>()
            .HasIndex(t => t.Token);

        modelBuilder.Entity<AdminLoginToken>()
            .HasIndex(t => t.ExpiresAt);

        modelBuilder.Entity<AdminLoginToken>()
            .HasIndex(t => t.AdminEmail);
    }
}
