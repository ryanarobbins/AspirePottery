using AspirePottery.ApiService.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace AspirePottery.ApiService.Data;

public class PotteryDbContext(DbContextOptions<PotteryDbContext> options) : DbContext(options)
{
    public DbSet<PotteryItem> PotteryItems => Set<PotteryItem>();
    public DbSet<KilnFiring> KilnFirings => Set<KilnFiring>();
    public DbSet<KilnFiringItem> KilnFiringItems => Set<KilnFiringItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<KilnFiringItem>()
            .HasKey(kfi => new { kfi.KilnFiringId, kfi.PotteryItemId });

        modelBuilder.Entity<KilnFiringItem>()
            .HasOne(kfi => kfi.KilnFiring)
            .WithMany(kf => kf.KilnFiringItems)
            .HasForeignKey(kfi => kfi.KilnFiringId);

        modelBuilder.Entity<KilnFiringItem>()
            .HasOne(kfi => kfi.PotteryItem)
            .WithMany(pi => pi.KilnFiringItems)
            .HasForeignKey(kfi => kfi.PotteryItemId);
    }
}
