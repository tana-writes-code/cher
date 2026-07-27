
using Cher.Models;

namespace Cher.Components.Services.Rules;

/// <summary>Scores whether the outfit's colors form a coherent palette (neutral, monochrome, or same temperature).</summary>
public class ColorHarmonyRule : IFashionRule
{
    public string Name => "Color Harmony";
    public int Weight => 1;

    private static readonly HashSet<string> NeutralColors =
        new(StringComparer.OrdinalIgnoreCase) { "Black", "White", "Gray", "Grey", "Beige", "Navy", "Cream", "Brown" };

    private static readonly HashSet<string> WarmColors =
        new(StringComparer.OrdinalIgnoreCase) { "Red", "Orange", "Yellow", "Brown", "Rust", "Coral" };

    private static readonly HashSet<string> CoolColors =
        new(StringComparer.OrdinalIgnoreCase) { "Blue", "Green", "Purple", "Pink", "Teal" };

    public RuleResult Evaluate(Outfit outfit, MatchContext context)
    {
        var colors = new[] { outfit.Top.Color, outfit.Bottom.Color, outfit.Shoes.Color };

        if (colors.Any(c => NeutralColors.Contains(c)))
            return new RuleResult(10, "Neutral tones anchor the palette");

        bool allWarm = colors.All(c => WarmColors.Contains(c));
        bool allCool = colors.All(c => CoolColors.Contains(c));

        if (allWarm)
            return new RuleResult(12, "Warm color palette feels cohesive");
        if (allCool)
            return new RuleResult(12, "Cool color palette feels cohesive");

        bool mixedWarmCool = colors.Any(c => WarmColors.Contains(c)) && colors.Any(c => CoolColors.Contains(c));
        if (mixedWarmCool)
            return new RuleResult(-6, "Warm and cool tones clash slightly");

        return new RuleResult(0);
    }
}
