
using Cher.Models;

namespace Cher.Components.Services.Rules;

/// <summary>Checks each item's style is appropriate for the chosen occasion.</summary>
public class OccasionRule : IFashionRule
{
    public string Name => "Occasion Fit";
    public int Weight => 2;

    public RuleResult Evaluate(Outfit outfit, MatchContext context)
    {
        var styles = new[] { outfit.Top.Style, outfit.Bottom.Style, outfit.Shoes.Style };

        bool allValid = styles.All(s => IsValid(s, context.Occasion));

        return allValid
            ? new RuleResult(12, $"Style matches a {context.Occasion} occasion")
            : new RuleResult(-10, $"Some pieces feel off for a {context.Occasion} occasion");
    }

    private static bool IsValid(ClothingStyle style, OccasionType occasion) => occasion switch
    {
        OccasionType.School => style is ClothingStyle.Casual or ClothingStyle.Streetwear or ClothingStyle.SmartCasual,
        OccasionType.Work => style is ClothingStyle.Formal or ClothingStyle.SmartCasual or ClothingStyle.Minimalist,
        OccasionType.Party => style is ClothingStyle.Formal or ClothingStyle.Trendy or ClothingStyle.Bohemian,
        OccasionType.Formal => style is ClothingStyle.Formal,
        OccasionType.Sport => style is ClothingStyle.Sporty,
        OccasionType.Date => style is ClothingStyle.Trendy or ClothingStyle.SmartCasual or ClothingStyle.Formal,
        OccasionType.Travel => style is ClothingStyle.Casual or ClothingStyle.Sporty or ClothingStyle.Streetwear,
        _ => true
    };
}
