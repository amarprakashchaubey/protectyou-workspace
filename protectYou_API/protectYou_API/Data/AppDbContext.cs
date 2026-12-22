using Microsoft.EntityFrameworkCore;
using protectYou_API.Models;

namespace ProtectYou.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Claim> Claims => Set<Claim>();

    public DbSet<ClaimStatusHistory> ClaimStatusHistories
        => Set<ClaimStatusHistory>();

    public DbSet<ClaimMessage> ClaimMessages
        => Set<ClaimMessage>();

    public DbSet<ClaimDocument> ClaimDocuments
        => Set<ClaimDocument>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Claim>()
            .HasIndex(c => c.ClaimNumber)
            .IsUnique();

        modelBuilder.Entity<Claim>()
            .HasMany(c => c.StatusHistory)
            .WithOne(h => h.Claim)
            .HasForeignKey(h => h.ClaimId);

        modelBuilder.Entity<Claim>()
            .HasMany(c => c.Messages)
            .WithOne(m => m.Claim)
            .HasForeignKey(m => m.ClaimId);

        modelBuilder.Entity<Claim>()
            .HasMany(c => c.Documents)
            .WithOne(d => d.Claim)
            .HasForeignKey(d => d.ClaimId);
    }
}