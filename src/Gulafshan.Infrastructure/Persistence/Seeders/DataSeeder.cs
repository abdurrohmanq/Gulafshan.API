using Gulafshan.Domain.Entities;
using Gulafshan.Infrastructure.Persistence.Seeders.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Gulafshan.Infrastructure.Persistence.Seeders;

internal sealed class DataSeeder(
    ApplicationDbContext db,
    ILogger<DataSeeder> logger)
{
    private static readonly string ClassificatorsPath = Path.Combine(
        AppContext.BaseDirectory,
        "Persistence", "Seeders", "Classificators");

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await db.Countries.AnyAsync(cancellationToken))
        {
            logger.LogDebug("Seed data allaqachon mavjud — o'tkazib yuborildi");
            return;
        }

        await SeedCountryRegionCitiesAsync(cancellationToken);
    }

    private async Task SeedCountryRegionCitiesAsync(CancellationToken cancellationToken)
    {
        try
        {
            var regions = ReadJson<RegionSeedModel>("regions.json")
                .Where(r => r.IsDeleted == 0)
                .ToList();

            var cities = ReadJson<CitySeedModel>("cities.json")
                .Where(c => c.IsDeleted == 0)
                .ToList();

            if (regions.Count == 0)
            {
                logger.LogWarning("regions.json bo'sh yoki o'qilmadi");
                return;
            }

            // cities ni regionid bo'yicha guruhlash — asosiy aggregat qism
            var citiesByRegion = cities
                .GroupBy(c => c.RegionId, StringComparer.Ordinal)
                .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.Ordinal);

            var now = DateTimeOffset.UtcNow;
            var systemId = Guid.Empty;

            var country = new Country
            {
                Id = Guid.NewGuid(),
                Name = "O'zbekiston",
                NameEn = "Uzbekistan",
                NameRu = "Узбекистан",
                Code = "UZB",
                CreatedAt = now,
                UpdatedAt = now,
                CreatedBy = systemId,
                UpdatedBy = systemId
            };

            var regionEntities = new List<Region>(regions.Count);

            foreach (var rg in regions)
            {
                var region = new Region
                {
                    Id = Guid.NewGuid(),
                    CountryId = country.Id,
                    Name = rg.NameUz,
                    NameRu = rg.NameRu,
                    NameEn = rg.NameRu,
                    Code = rg.RegionCode,
                    CreatedAt = now,
                    UpdatedAt = now,
                    CreatedBy = systemId,
                    UpdatedBy = systemId
                };

                // Shu regionga tegishli shahar/tumanlarni bog'lash
                if (citiesByRegion.TryGetValue(rg.RegionCode, out var regionCities))
                {
                    foreach (var ct in regionCities)
                    {
                        region.Cities.Add(new City
                        {
                            Id = Guid.NewGuid(),
                            RegionId = region.Id,
                            Name = ct.NameUz,
                            NameRu = ct.NameRu,
                            NameEn = ct.NameRu,
                            Code = ct.AreaCode,
                            CreatedAt = now,
                            UpdatedAt = now,
                            CreatedBy = systemId,
                            UpdatedBy = systemId
                        });
                    }
                }

                regionEntities.Add(region);
                country.Regions.Add(region);
            }

            db.Countries.Add(country);
            await db.SaveChangesAsync(cancellationToken);

            var totalCities = regionEntities.Sum(r => r.Cities.Count);
            logger.LogInformation(
                "Seed: 1 mamlakat, {RegionCount} viloyat, {CityCount} tuman/shahar qo'shildi",
                regionEntities.Count, totalCities);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Seed data yuklashda xato yuz berdi");
        }
    }

    private static List<T> ReadJson<T>(string fileName)
    {
        var path = Path.Combine(ClassificatorsPath, fileName);
        if (!File.Exists(path))
            return [];

        using var stream = File.OpenRead(path);
        return JsonSerializer.Deserialize<List<T>>(stream,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? [];
    }
}
