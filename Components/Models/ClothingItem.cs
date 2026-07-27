using System.ComponentModel.DataAnnotations;

namespace Cher.Models;

/// <summary>
/// A single physical item of clothing owned by the user.
/// This is the atomic unit the recommendation engine operates on.
/// </summary>
public class ClothingItem
{
    public int Id { get; set; }

    // ---------- Identity ----------
    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public ClothingCategory Category { get; set; } = ClothingCategory.Top;

    // ---------- Fashion attributes ----------
    [Required, StringLength(30)]
    public string Color { get; set; } = string.Empty;

    /// <summary>Secondary/accent color, e.g. for patterned items. Optional.</summary>
    public string? SecondaryColor { get; set; }

    public ClothingStyle Style { get; set; } = ClothingStyle.Casual;

    public FitType Fit { get; set; } = FitType.Regular;

    public PatternType Pattern { get; set; } = PatternType.Solid;

    public MaterialType Material { get; set; } = MaterialType.Cotton;

    /// <summary>1 = very casual/loungewear, 5 = black-tie formal.</summary>
    [Range(1, 5)]
    public int FormalLevel { get; set; } = 2;

    // ---------- Contextual attributes ----------
    public WeatherType Weather { get; set; } = WeatherType.All;

    public SeasonType Season { get; set; } = SeasonType.AllYear;

    public OccasionType Occasion { get; set; } = OccasionType.Casual;

    // ---------- Extra metadata ----------
    [StringLength(50)]
    public string? Brand { get; set; }

    public string? SleeveLength { get; set; }

    // ---------- Media ----------
    public string ImageUrl { get; set; } = string.Empty;

    // ---------- User feedback / learning signal ----------
    public int LikeCount { get; set; }
    public int DislikeCount { get; set; }
    public bool IsFavorite { get; set; }

    // ---------- Wear tracking (future analytics) ----------
    public int TimesWorn { get; set; }
    public DateTime? LastWorn { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public enum ClothingCategory { Top, Bottom, Shoes, Accessory, Outerwear, Dress }

public enum ClothingStyle { Casual, Formal, Sporty, Streetwear, Trendy, SmartCasual, Bohemian, Minimalist }

public enum FitType { Loose, Regular, Fitted, Oversized }

public enum PatternType { Solid, Striped, Plaid, Floral, Polka, Animal, Graphic }

public enum MaterialType { Cotton, Denim, Wool, Leather, Silk, Polyester, Linen, Knit, Suede }

public enum WeatherType { Hot, Mild, Cold, Rainy, All }

public enum SeasonType { Spring, Summer, Autumn, Winter, AllYear }

public enum OccasionType { School, Work, Party, Casual, Formal, Sport, Date, Travel }
