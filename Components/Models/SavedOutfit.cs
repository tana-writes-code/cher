
namespace Cher.Models;

/// <summary>
/// Persisted record of an outfit the user generated and chose to keep (saved / liked).
/// Stores foreign keys rather than embedding items, since items are edited independently.
/// </summary>
public class SavedOutfit
{
    public int Id { get; set; }

    public int TopId { get; set; }
    public ClothingItem Top { get; set; } = default!;

    public int BottomId { get; set; }
    public ClothingItem Bottom { get; set; } = default!;

    public int ShoesId { get; set; }
    public ClothingItem Shoes { get; set; } = default!;

    /// <summary>Accessory item ids, stored as a simple comma-separated list to avoid an extra join table for now.</summary>
    public string AccessoryIdsCsv { get; set; } = string.Empty;

    public OccasionType Occasion { get; set; }
    public WeatherType Weather { get; set; }

    public int Score { get; set; }
    public bool Liked { get; set; }
    public bool Disliked { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? WornOn { get; set; }
}
