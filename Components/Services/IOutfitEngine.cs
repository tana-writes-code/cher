
using Cher.Models;

namespace Cher.Components.Services;

/// <summary>
/// Rule-based outfit generator. Deliberately has no dependency on EF Core or the database -
/// it just takes an in-memory wardrobe and a context, and returns scored outfits. This makes
/// it trivial to unit test and keeps "how do I pick clothes" separate from "where is data stored".
/// </summary>
public interface IOutfitEngine
{
    /// <summary>
    /// Generates every viable Top/Bottom/Shoes(+Outerwear+Accessories) combination from the
    /// wardrobe, scores each one against every registered rule, and returns the best <paramref name="count"/>
    /// distinct outfits ordered by score (highest first).
    /// </summary>
    List<Outfit> GenerateTopOutfits(IReadOnlyList<ClothingItem> wardrobe, MatchContext context, int count = 5);

    /// <summary>Convenience wrapper returning just the single best outfit, or null if the wardrobe can't form one.</summary>
    Outfit? GenerateBestOutfit(IReadOnlyList<ClothingItem> wardrobe, MatchContext context);

    /// <summary>Re-scores an already-assembled outfit (e.g. one the user hand-picked) so the UI can show its breakdown.</summary>
    Outfit ScoreOutfit(ClothingItem top, ClothingItem bottom, ClothingItem shoes,
        IEnumerable<ClothingItem>? accessories, ClothingItem? outerwear, MatchContext context);
}
