
using Cher.Models;

namespace Cher.Components.Services.Rules;

/// <summary>New rule: one statement pattern reads intentional; two+ loud patterns clash.</summary>
public class PatternBalanceRule : IFashionRule
{
    public string Name => "Pattern Balance";
    public int Weight => 1;

    public RuleResult Evaluate(Outfit outfit, MatchContext context)
    {
        var patterns = new[] { outfit.Top.Pattern, outfit.Bottom.Pattern, outfit.Shoes.Pattern };
        int patterned = patterns.Count(p => p != PatternType.Solid);

        return patterned switch
        {
            0 => new RuleResult(2, "Clean solids keep it simple"),
            1 => new RuleResult(6, "A single pattern stands out nicely"),
            _ => new RuleResult(-7, "Multiple patterns compete with each other")
        };
    }
}
