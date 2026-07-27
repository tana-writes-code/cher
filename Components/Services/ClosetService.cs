
using Cher.Models;
using Microsoft.EntityFrameworkCore;

namespace Cher.Components.Services;

/// <summary>
/// Owns persistence for the closet: clothing item CRUD, feedback (like/dislike/favorite),
/// and saved outfits. Outfit *scoring* logic itself lives in <see cref="IOutfitEngine"/> -
/// this service just loads the wardrobe from MySQL and hands it to the engine.
/// </summary>
public class ClosetService
{
    private readonly IDbContextFactory<CherDbContext> _dbFactory;
    private readonly IOutfitEngine _engine;

    public ClosetService(IDbContextFactory<CherDbContext> dbFactory, IOutfitEngine engine)
    {
        _dbFactory = dbFactory;
        _engine = engine;
    }

    // ----------------------------
    // CLOTHING ITEM MANAGEMENT
    // ----------------------------

    public async Task AddItemAsync(ClothingItem item)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.ClothingItems.Add(item);
        await db.SaveChangesAsync();
    }

    public async Task<List<ClothingItem>> GetAllItemsAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.ClothingItems.OrderByDescending(i => i.CreatedAt).ToListAsync();
    }

    public async Task<ClothingItem?> GetByIdAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.ClothingItems.FindAsync(id);
    }

    public async Task<List<ClothingItem>> GetByCategoryAsync(ClothingCategory category)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.ClothingItems.Where(i => i.Category == category).ToListAsync();
    }

    public async Task DeleteItemAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var item = await db.ClothingItems.FindAsync(id);
        if (item is null) return;

        db.ClothingItems.Remove(item);
        await db.SaveChangesAsync();
    }

    public async Task LikeItemAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var item = await db.ClothingItems.FindAsync(id);
        if (item is null) return;

        item.LikeCount++;
        await db.SaveChangesAsync();
    }

    public async Task DislikeItemAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var item = await db.ClothingItems.FindAsync(id);
        if (item is null) return;

        item.DislikeCount++;
        await db.SaveChangesAsync();
    }

    public async Task ToggleFavoriteAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var item = await db.ClothingItems.FindAsync(id);
        if (item is null) return;

        item.IsFavorite = !item.IsFavorite;
        await db.SaveChangesAsync();
    }

    public async Task MarkWornAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var item = await db.ClothingItems.FindAsync(id);
        if (item is null) return;

        item.TimesWorn++;
        item.LastWorn = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }

    // ----------------------------
    // OUTFIT GENERATION
    // ----------------------------

    /// <summary>Generates the single best outfit for the given context, or null if the closet can't form one yet.</summary>
    public async Task<Outfit?> GenerateBestOutfitAsync(MatchContext context)
    {
        var wardrobe = await GetAllItemsAsync();
        return _engine.GenerateBestOutfit(wardrobe, context);
    }

    /// <summary>Generates several ranked alternatives so the UI can offer a "regenerate / next option" flow.</summary>
    public async Task<List<Outfit>> GenerateOutfitOptionsAsync(MatchContext context, int count = 5)
    {
        var wardrobe = await GetAllItemsAsync();
        return _engine.GenerateTopOutfits(wardrobe, context, count);
    }

    // ----------------------------
    // SAVED OUTFITS
    // ----------------------------

    public async Task SaveOutfitAsync(Outfit outfit, MatchContext context, bool liked)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var saved = new SavedOutfit
        {
            TopId = outfit.Top.Id,
            BottomId = outfit.Bottom.Id,
            ShoesId = outfit.Shoes.Id,
            AccessoryIdsCsv = string.Join(',', outfit.Accessories.Select(a => a.Id)),
            Occasion = context.Occasion,
            Weather = context.Weather,
            Score = outfit.Score,
            Liked = liked,
            Disliked = !liked
        };

        db.SavedOutfits.Add(saved);
        await db.SaveChangesAsync();
    }

    public async Task<List<SavedOutfit>> GetSavedOutfitsAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.SavedOutfits
            .Include(o => o.Top)
            .Include(o => o.Bottom)
            .Include(o => o.Shoes)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }
}
