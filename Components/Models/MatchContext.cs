
namespace Cher.Models;

/// <summary>
/// The situational context the outfit generator scores every candidate combination against.
/// </summary>
public class MatchContext
{
    public WeatherType Weather { get; set; } = WeatherType.All;
    public OccasionType Occasion { get; set; } = OccasionType.Casual;
    public SeasonType Season { get; set; } = SeasonType.AllYear;

    /// <summary>Actual/forecast temperature in Celsius, if known. Refines the Weather rule.</summary>
    public double? TemperatureCelsius { get; set; }

    /// <summary>Preferred style, e.g. "lean more Streetwear today". Optional filter/boost.</summary>
    public ClothingStyle? PreferredStyle { get; set; }

    /// <summary>1-5, how dressed up the user wants to be; overrides Occasion's default formal level if set.</summary>
    public int? DesiredFormalLevel { get; set; }
}
