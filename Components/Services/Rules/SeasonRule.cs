
using Cher.Models;

namespace Cher.Components.Services.Rules;

/// <summary>New rule: rewards items whose season matches the current context (or are season-agnostic).</summary>
public class SeasonRule : IFashionRule
{
    public string Name => "Seasonality";
    public int Weight => 1;

    public RuleResult Evaluate(Outfit outfit, MatchContext context)
    {
        if (context.Season == SeasonType.AllYear)
            return new RuleResult(0);

        var seasons = outfit.AllItems.Select(i => i.Season).ToList();
        int mismatches = seasons.Count(s => s != SeasonType.AllYear && s != context.Season);

        if (mismatches == 0)
            return new RuleResult(6, $"Everything works for {context.Season}");

        return new RuleResult(-4 * mismatches, $"{mismatches} item(s) are out of season for {context.Season}");
    }
}
