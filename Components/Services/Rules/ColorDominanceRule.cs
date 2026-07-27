
using Cher.Models;

namespace Cher.Components.Services.Rules;

/// <summary>Rewards outfits that don't juggle too many distinct colors at once.</summary>
public class ColorDominanceRule : IFashionRule
{
    public string Name => "Color Balance";
    public int Weight => 1;

    public RuleResult Evaluate(Outfit outfit, MatchContext context)
    {
        var colors = new[] { outfit.Top.Color, outfit.Bottom.Color, outfit.Shoes.Color };
        int distinct = colors.Distinct(StringComparer.OrdinalIgnoreCase).Count();

        return distinct switch
        {
            1 => new RuleResult(15, "Monochrome look ties everything together"),
            2 => new RuleResult(8, "Two-tone palette keeps things clean"),
            _ => new RuleResult(-5, "Three+ colors compete for attention")
        };
    }
}
