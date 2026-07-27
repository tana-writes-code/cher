
using Cher.Models;

namespace Cher.Components.Services.Rules;

/// <summary>Penalizes items unsuited to the selected weather; "All" weather items always pass, with a small penalty for being generic.</summary>
public class WeatherRule : IFashionRule
{
    public string Name => "Weather Suitability";
    public int Weight => 2;

    public RuleResult Evaluate(Outfit outfit, MatchContext context)
    {
        var items = outfit.AllItems.Where(i => i is not null);
        int score = 0;
        int mismatches = 0;
        int matches = 0;

        foreach (var itemWeather in items.Select(i => i.Weather))
        {
            if (itemWeather == WeatherType.All)
                score += 2;
            else if (itemWeather == context.Weather)
            {
                score += 6;
                matches++;
            }
            else
            {
                score -= 6;
                mismatches++;
            }
        }

        if (mismatches > 0)
            return new RuleResult(score, $"{mismatches} item(s) aren't ideal for {context.Weather} weather");
        if (matches > 0)
            return new RuleResult(score, $"Well suited to {context.Weather} weather");

        return new RuleResult(score);
    }
}
