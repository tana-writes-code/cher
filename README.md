# Cher — Smart Digital Closet & Outfit Recommendation System

.NET 8 Blazor Server app that catalogues your wardrobe and generates outfit combinations
using a weighted, rule-based recommendation engine.

## Stack
- .NET 8 / Blazor Server (Interactive Server render mode)
- Entity Framework Core 8 + Pomelo MySQL provider
- MySQL 8

## Architecture

```
Program.cs                     App wiring: DbContextFactory, DI, middleware pipeline
Components/
  App.razor                    Single router (was previously duplicated with Routes.razor)
  Layout/MainLayout.razor       Topbar + nav shell
  AvatarPreview.razor           Layered outfit preview (inline SVG base, no missing asset)
  Pages/
    Home.razor                  Landing page
    Closet.razor                Wardrobe grid: search/filter/sort, like/dislike/favorite/delete
    AddItem.razor                Add-clothing form (EditForm + validation)
    OutfitGenerator.razor        "/outfits" — generate, score, explain, save
  Services/
    ClosetService.cs             CRUD + persistence (uses IDbContextFactory, safe for Blazor Server)
    IOutfitEngine.cs / OutfitEngine.cs   Pure, EF-free rule-based scoring/generation engine
    Rules/                        11 IFashionRule implementations (color, weather, occasion,
                                   season, formality, pattern, material, layering, proportion,
                                   accessorizing, color balance)
Models/
  ClothingItem.cs                Enum-backed wardrobe item (category, style, fit, pattern,
                                   material, formality, season, weather, occasion, wear tracking)
  Outfit.cs                      Generated result: items + score + per-rule breakdown + reasons
  MatchContext.cs                Situational context passed into the engine
  SavedOutfit.cs                 Persisted liked/saved outfits
  CherDbContext.cs                EF Core context (enums stored as readable strings in MySQL)
```

## Running locally

1. Point `ConnectionStrings:DefaultConnection` in `appsettings.json` at a local MySQL 8 server
   (consider moving the password into `dotnet user-secrets` instead of committing it in plaintext).
2. Generate the initial migration (see `Migrations/README.md` for why it isn't checked in):
   ```bash
   dotnet ef migrations add InitialCreate
   ```
3. `dotnet run` — pending migrations are applied automatically in the Development environment.

## Design system
Palette (sage green / dusty rose / warm beige / cream / soft brown) and shared tokens
(radius, shadow, motion) live in `wwwroot/app.css`. Every page pulls from those tokens
instead of defining its own one-off colors, which is what caused the old "CSS not applying
consistently" bug — several pages had duplicate, conflicting class definitions.
