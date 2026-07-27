
using Cher.Models;

namespace Cher.Components.Services.Rules;

/// <summary>New rule: a couple of well-known material pairings get a small bonus (e.g. denim + leather); no hard penalties since most combos are fine.</summary>
public class MaterialCompatibilityRule : IFashionRule
{
    public string Name => "Material Pairing";
    public int Weight => 1;

    private static readonly HashSet<(MaterialType, MaterialType)> GoodPairs = new()
    {
        (MaterialType.Denim, MaterialType.Leather),
        (MaterialType.Leather, MaterialType.Denim),
        (MaterialType.Cotton, MaterialType.Denim),
        (MaterialType.Denim, MaterialType.Cotton),
        (MaterialType.Wool, MaterialType.Leather),
        (MaterialType.Leather, MaterialType.Wool),
        (MaterialType.Silk, MaterialType.Wool),
        (MaterialType.Wool, MaterialType.Silk),
    };

    public RuleResult Evaluate(Outfit outfit, MatchContext context)
    {
        var pair = (outfit.Top.Material, outfit.Bottom.Material);
        return GoodPairs.Contains(pair)
            ? new RuleResult(5, $"{outfit.Top.Material} and {outfit.Bottom.Material} pair well")
            : new RuleResult(0);
    }
}
