
using Microsoft.EntityFrameworkCore;

namespace Cher.Models;

public class CherDbContext : DbContext
{
    public CherDbContext(DbContextOptions<CherDbContext> options)
        : base(options)
    {
    }

    public DbSet<ClothingItem> ClothingItems => Set<ClothingItem>();
    public DbSet<SavedOutfit> SavedOutfits => Set<SavedOutfit>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var item = modelBuilder.Entity<ClothingItem>();

        // Store enums as readable strings in MySQL instead of opaque ints,
        // so the data is inspectable and safe to reorder later.
        item.Property(i => i.Category).HasConversion<string>().HasMaxLength(20);
        item.Property(i => i.Style).HasConversion<string>().HasMaxLength(20);
        item.Property(i => i.Fit).HasConversion<string>().HasMaxLength(20);
        item.Property(i => i.Pattern).HasConversion<string>().HasMaxLength(20);
        item.Property(i => i.Material).HasConversion<string>().HasMaxLength(20);
        item.Property(i => i.Weather).HasConversion<string>().HasMaxLength(20);
        item.Property(i => i.Season).HasConversion<string>().HasMaxLength(20);
        item.Property(i => i.Occasion).HasConversion<string>().HasMaxLength(20);

        // Outfit generation always filters by category first - index it.
        item.HasIndex(i => i.Category);

        // Restrict (not Cascade) on all three: a SavedOutfit references three rows in the
        // same ClothingItems table, and MySQL rejects multiple cascade paths to one table.
        var outfit = modelBuilder.Entity<SavedOutfit>();
        outfit.HasOne(o => o.Top).WithMany().HasForeignKey(o => o.TopId).OnDelete(DeleteBehavior.Restrict);
        outfit.HasOne(o => o.Bottom).WithMany().HasForeignKey(o => o.BottomId).OnDelete(DeleteBehavior.Restrict);
        outfit.HasOne(o => o.Shoes).WithMany().HasForeignKey(o => o.ShoesId).OnDelete(DeleteBehavior.Restrict);
    }
}
