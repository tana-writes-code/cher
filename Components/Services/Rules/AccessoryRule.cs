
using Cher.Models;

namespace Cher.Components.Services.Rules;

/// <summary>A single accessory usually elevates an outfit; three or more starts to look cluttered.</summary>
public class AccessoryRule : IFashionRule
{
    public string Name => "Accessorizing";
    public int Weight => 1;

    public RuleResult Evaluate(Outfit outfit, MatchContext context)
    {
        int count = outfit.Accessories.Count;

        return count switch
        {
            1 => new RuleResult(8, "One accessory adds a finishing touch"),
            2 => new RuleResult(3, "Two accessories still feel intentional"),
            > 2 => new RuleResult(-10, "Too many accessories crowd the look"),
            _ => new RuleResult(0)
        };
    }
}
