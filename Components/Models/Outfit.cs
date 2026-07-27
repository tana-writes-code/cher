
namespace Cher.Models;

/// <summary>
/// A generated outfit combination plus the full scoring breakdown that produced it.
/// One model replaces the old duplicate Outfit / OutfitResult pair.
/// </summary>
public class Outfit
{
    public ClothingItem Top { get; set; } = default!;
    public ClothingItem Bottom { get; set; } = default!;
    public ClothingItem Shoes { get; set; } = default!;
    public List<ClothingItem> Accessories { get; set; } = new();

    /// <summary>Optional outer layer (jacket/coat) for cold-weather outfits.</summary>
    public ClothingItem? Outerwear { get; set; }

    /// <summary>Total weighted score across every rule (can be negative).</summary>
    public int Score { get; set; }

    /// <summary>Score normalized to 0-100 for a friendly UI display.</summary>
    public int ScorePercent { get; set; }

    /// <summary>Per-rule score breakdown, e.g. "Color Harmony": 12.</summary>
    public Dictionary<string, int> RuleScores { get; set; } = new();

    /// <summary>Human-readable reasons the outfit was chosen, for the "why this outfit" card.</summary>
    public List<string> Reasons { get; set; } = new();

    public IEnumerable<ClothingItem> AllItems
    {
        get
        {
            yield return Top;
            yield return Bottom;
            yield return Shoes;
            if (Outerwear is not null) yield return Outerwear;
            foreach (var a in Accessories) yield return a;
        }
    }
}
