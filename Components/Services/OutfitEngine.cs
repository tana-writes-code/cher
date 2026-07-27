
using Cher.Components.Services.Rules;
using Cher.Models;

namespace Cher.Components.Services;

/// <summary>
/// Default rule-based implementation of <see cref="IOutfitEngine"/>.
/// Registered as a singleton in DI - it holds no mutable state of its own (the rule list
/// is fixed at construction), so one instance can safely serve every user's request.
/// </summary>
public class OutfitEngine : IOutfitEngine
{
    // A cap on how many Top x Bottom x Shoes combinations we'll actually score.
    // For a realistic closet (tens of items per category) this never triggers; it exists so a
    // wardrobe with hundreds of items per category can't make outfit generation hang the UI.
    private const int MaxCombosToEvaluate = 4000;

    private readonly List<IFashionRule> _rules = new()
    {
        new ColorHarmonyRule(),
        new ColorDominanceRule(),
        new ProportionRule(),
        new AccessoryRule(),
        new OccasionRule(),
        new WeatherRule(),
        new SeasonRule(),
        new FormalityRule(),
        new PatternBalanceRule(),
        new MaterialCompatibilityRule(),
        new LayeringRule(),
    };

    public List<Outfit> GenerateTopOutfits(IReadOnlyList<ClothingItem> wardrobe, MatchContext context, int count = 5)
    {
        var tops = wardrobe.Where(i => i.Category == ClothingCategory.Top).ToList();
        var bottoms = wardrobe.Where(i => i.Category == ClothingCategory.Bottom).ToList();
        var shoes = wardrobe.Where(i => i.Category == ClothingCategory.Shoes).ToList();
        var accessories = wardrobe.Where(i => i.Category == ClothingCategory.Accessory).ToList();
        var outerwear = wardrobe.Where(i => i.Category == ClothingCategory.Outerwear).ToList();

        // Note: Dress-category items are not yet part of generation (an Outfit currently
        // always needs a Top + Bottom). Supporting one-piece dresses as a Top/Bottom
        // substitute is a natural next step, flagged for a future pass.
        if (tops.Count == 0 || bottoms.Count == 0 || shoes.Count == 0)
            return new List<Outfit>();

        var combos = BuildCombos(tops, bottoms, shoes);

        // Accessory/outerwear choice doesn't depend on which Top/Bottom/Shoes were picked
        // under the current rule set (no rule cross-references accessory color against the
        // rest of the outfit yet), so we compute the best selection once instead of per-combo.
        var bestAccessories = PickBestAccessories(accessories, context);
        var bestOuterwear = PickBestOuterwear(outerwear, context);

        var results = combos
            .Select(c => ScoreOutfit(c.top, c.bottom, c.shoe, bestAccessories, bestOuterwear, context))
            .OrderByDescending(o => o.Score)
            .ToList();

        return results.Take(count).ToList();
    }

    public Outfit? GenerateBestOutfit(IReadOnlyList<ClothingItem> wardrobe, MatchContext context) =>
        GenerateTopOutfits(wardrobe, context, count: 1).FirstOrDefault();

    public Outfit ScoreOutfit(ClothingItem top, ClothingItem bottom, ClothingItem shoes,
        IEnumerable<ClothingItem>? accessories, ClothingItem? outerwear, MatchContext context)
    {
        var outfit = new Outfit
        {
            Top = top,
            Bottom = bottom,
            Shoes = shoes,
            Accessories = accessories?.ToList() ?? new List<ClothingItem>(),
            Outerwear = outerwear
        };

        int total = 0;
        foreach (var rule in _rules)
        {
            var result = rule.Evaluate(outfit, context);
            int weighted = result.Score * rule.Weight;
            total += weighted;
            outfit.RuleScores[rule.Name] = weighted;

            if (weighted != 0 && !string.IsNullOrWhiteSpace(result.Reason))
                outfit.Reasons.Add(result.Reason!);
        }

        outfit.Score = total;
        outfit.ScorePercent = NormalizeToPercent(total);
        return outfit;
    }

    private static IEnumerable<(ClothingItem top, ClothingItem bottom, ClothingItem shoe)> BuildCombos(
        List<ClothingItem> tops, List<ClothingItem> bottoms, List<ClothingItem> shoes)
    {
        long total = (long)tops.Count * bottoms.Count * shoes.Count;
        var all = from t in tops from b in bottoms from s in shoes select (t, b, s);

        if (total <= MaxCombosToEvaluate)
            return all;

        // Deterministic even-spread sampling (every Nth combo) rather than taking the first N,
        // so a huge wardrobe still gets a representative sample instead of favoring early items.
        int step = (int)Math.Ceiling(total / (double)MaxCombosToEvaluate);
        return all.Where((_, index) => index % step == 0);
    }

    /// <summary>
    /// Picks the single best accessory for the context. Under the current rule set, exactly one
    /// well-chosen accessory scores higher than zero, one, or three+ (see AccessoryRule), so this
    /// intentionally does not try to stack multiple accessories - that would need a rule that
    /// rewards accessory-to-outfit color matching first.
    /// </summary>
    private static List<ClothingItem> PickBestAccessories(List<ClothingItem> accessories, MatchContext context)
    {
        if (accessories.Count == 0)
            return new List<ClothingItem>();

        var best = accessories
            .Where(a => a.Occasion == context.Occasion || a.Occasion == OccasionType.Casual)
            .OrderByDescending(a => a.IsFavorite)
            .ThenByDescending(a => a.LikeCount - a.DislikeCount)
            .FirstOrDefault();

        best ??= accessories.OrderByDescending(a => a.LikeCount - a.DislikeCount).First();
        return new List<ClothingItem> { best };
    }

    private static ClothingItem? PickBestOuterwear(List<ClothingItem> outerwear, MatchContext context)
    {
        bool needsLayer = context.Weather == WeatherType.Cold || context.TemperatureCelsius is < 12;
        if (!needsLayer || outerwear.Count == 0)
            return null;

        return outerwear
            .OrderByDescending(o => o.Weather == context.Weather)
            .ThenByDescending(o => o.IsFavorite)
            .ThenByDescending(o => o.LikeCount - o.DislikeCount)
            .First();
    }

    /// <summary>
    /// Maps a raw weighted score onto a friendly 0-100 range for the UI's score badge.
    /// The min/max bounds are a heuristic estimate of realistic worst/best totals across all
    /// current rules and weights, not a mathematical guarantee - they should be revisited if
    /// rules or weights change significantly.
    /// </summary>
    private static int NormalizeToPercent(int score)
    {
        const int min = -60;
        const int max = 90;
        int clamped = Math.Clamp(score, min, max);
        return (int)Math.Round((clamped - min) / (double)(max - min) * 100);
    }
}
