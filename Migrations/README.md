# Migrations

The old `InitialCreate` migration was deleted because the data model changed substantially
in this refactor (new enum-backed columns, new `SavedOutfits` table, new fields on
`ClothingItem`). Regenerate it locally, where the .NET SDK and `dotnet-ef` tool are installed:

```bash
dotnet tool install --global dotnet-ef   # if you don't have it already
dotnet ef migrations add InitialCreate
dotnet ef database update
```

This needs a real MySQL server reachable at the connection string in `appsettings.json`
(or `appsettings.Development.json`). If you already have data in the old schema you want to
keep, back it up first - the enum columns are stored as strings, so old integer/string
category values may need a manual one-time data fix after the migration runs.
