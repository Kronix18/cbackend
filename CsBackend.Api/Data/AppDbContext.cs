using CsBackend.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CsBackend.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<BaseUser> Users { get; set; } = null!;
    
    public DbSet<Stock> Stocks { get; set; } = null!;
    public DbSet<TechnicalData> TechnicalData { get; set; } = null!;
    public DbSet<CompanyInfo> CompanyInfo { get; set; } = null!;
    public DbSet<IngestionState> IngestionState { get; set; } = null!;
    
    public DbSet<TechnicalIndicator> TechnicalIndicators { get; set; } = null!;
    public DbSet<ScreeningCriteria> ScreeningCriteria { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<BaseUser>()
            .HasDiscriminator<string>("UserType")
            .HasValue<FreeUser>("Free")
            .HasValue<PremiumUser>("Premium")
            .HasValue<AdminUser>("Admin")
            .HasValue<EnterpriseUser>("Enterprise");

        modelBuilder.Entity<TechnicalData>()
            .HasIndex(t => new { t.Symbol, t.Date })
            .IsUnique();
        modelBuilder.Entity<TechnicalData>()
            .HasIndex(t => t.Symbol);
        modelBuilder.Entity<TechnicalData>()
            .HasIndex(t => t.Date);

        modelBuilder.Entity<TechnicalIndicator>()
            .HasIndex(i => new { i.Symbol, i.Date })
            .IsUnique();
        modelBuilder.Entity<TechnicalIndicator>()
            .HasIndex(i => i.Symbol);

        modelBuilder.Entity<ScreeningCriteria>()
            .HasIndex(s => s.UserId);

        modelBuilder.Entity<CompanyInfo>()
            .HasIndex(c => c.Symbol)
            .IsUnique();
        modelBuilder.Entity<CompanyInfo>()
            .HasIndex(c => c.Sector);
        modelBuilder.Entity<CompanyInfo>()
            .HasIndex(c => c.Industry);
    }
}