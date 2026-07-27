
using Cher.Models;

namespace Cher.Components.Services.Rules;

/// <summary>New rule: rewards adding outerwear in cold weather, and mildly penalizes wearing a coat when it's hot.</summary>
public class LayeringRule : IFashionRule
{
    public string Name => "Layering";
    public int Weight => 1;

    public RuleResult Evaluate(Outfit outfit, MatchContext context)
    {
        bool cold = context.Weather == WeatherType.Cold || context.TemperatureCelsius is < 12;
        bool hot = context.Weather == WeatherType.Hot || context.TemperatureCelsius is > 26;

        if (cold && outfit.Outerwear is not null)
            return new RuleResult(9, "Outerwear layer keeps things warm");
        if (cold && outfit.Outerwear is null)
            return new RuleResult(-5, "Could use a layer for the cold");
        if (hot && outfit.Outerwear is not null)
            return new RuleResult(-6, "An extra layer isn't needed in the heat");

        return new RuleResult(0);
    }
}
