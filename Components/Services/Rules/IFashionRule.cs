
using Cher.Models;

namespace Cher.Components.Services.Rules;

/// <summary>
/// Result of a single rule evaluating a single candidate outfit: a signed score
/// contribution plus an optional human-readable reason shown on the "why this outfit" card.
/// A reason is only returned when the rule meaningfully helped or hurt the outfit,
/// not for neutral/zero results, to keep the explanation list free of noise.
/// </summary>
public readonly record struct RuleResult(int Score, string? Reason = null);

public interface IFashionRule
{
    /// <summary>Display name used in the score breakdown, e.g. "Color Harmony".</summary>
    string Name { get; }

    /// <summary>Multiplier applied to the raw score this rule returns, so some rules can matter more than others.</summary>
    int Weight { get; }

    RuleResult Evaluate(Outfit outfit, MatchContext context);
}
