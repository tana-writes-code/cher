
using Cher.Models;

namespace Cher.Components.Services.Rules;

/// <summary>Silhouette balance: pairing a loose piece with a fitted one reads intentional; loose-on-loose reads sloppy.</summary>
public class ProportionRule : IFashionRule
{
    public string Name => "Silhouette Balance";
    public int Weight => 1;

    public RuleResult Evaluate(Outfit outfit, MatchContext context)
    {
        var top = outfit.Top.Fit;
        var bottom = outfit.Bottom.Fit;

        bool oneLoose = top is FitType.Loose or FitType.Oversized;
        bool oneFitted = bottom is FitType.Fitted or FitType.Regular;
        bool bottomLoose = bottom is FitType.Loose or FitType.Oversized;

        if (oneLoose && oneFitted)
            return new RuleResult(10, "Loose top balances a fitted bottom");

        if (oneLoose && bottomLoose)
            return new RuleResult(-8, "Loose top and loose bottom read shapeless together");

        if (top == FitType.Fitted && bottom == FitType.Fitted)
            return new RuleResult(4, "Fitted top and bottom create a sleek line");

        return new RuleResult(0);
    }
}
