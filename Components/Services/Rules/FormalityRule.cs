
using Cher.Models;

namespace Cher.Components.Services.Rules;

/// <summary>New rule: penalizes mixing very casual pieces with very formal ones (e.g. gym shoes with a blazer).</summary>
public class FormalityRule : IFashionRule
{
    public string Name => "Formality Match";
    public int Weight => 1;

    public RuleResult Evaluate(Outfit outfit, MatchContext context)
    {
        var levels = new[] { outfit.Top.FormalLevel, outfit.Bottom.FormalLevel, outfit.Shoes.FormalLevel };
        int spread = levels.Max() - levels.Min();

        int? target = context.DesiredFormalLevel;
        int targetPenalty = 0;
        if (target.HasValue)
        {
            double avg = levels.Average();
            targetPenalty = (int)(Math.Abs(avg - target.Value) * -3);
        }

        return spread switch
        {
            0 => new RuleResult(8 + targetPenalty, "Consistent formality throughout"),
            1 => new RuleResult(3 + targetPenalty),
            _ => new RuleResult(-6 * spread + targetPenalty, "Formality level jumps around too much")
        };
    }
}
