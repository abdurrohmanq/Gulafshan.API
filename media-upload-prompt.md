# Claude Code — ProductMedia upload tizimini to'liq realizatsiya qilish

## Kontekst

`ProductMedia` entity allaqachon yaratilgan va domain layerda mavjud. Endi qolgan qismlarni realizatsiya qilish kerak: storage interface, MinIO implementatsiya, image processing, upload/delete handlerlar, endpoint lar, va konfiguratsiya.

Ishlashdan oldin CLAUDE.md ni o'qi. Barcha qoidalar kuchda.

---

## Mavjud narsalar (o'zgartirma)

`ProductMedia` entity allaqachon domain da bor. Uni o'zgartirma, unga mos ravishda qolganini yoz.

`MediaType` enum allaqachon bor:
```csharp
public enum MediaType
{
    Image = 1,
    Video = 2
}
```

---

## 1-qadam: NuGet paketlar o'rnatish

```bash
# Infrastructure project ga
cd src/Gulafshan.Infrastructure
dotnet add package Minio
dotnet add package SixLabors.ImageSharp

# API project ga (IFormFile uchun)
# allaqachon bo'lishi kerak, agar yo'q bo'lsa:
cd src/Gulafshan.API
dotnet add package Microsoft.AspNetCore.Http.Features
```

---

## 2-qadam: Application layer — interface va yordamchi tiplar

### `Application/Common/Interfaces/IStorageService.cs`

```csharp
namespace Gulafshan.Application.Common.Interfaces;

public interface IStorageService
{
    /// <summary>
    /// Rasmni yuklash — avtomatik 3 xil o'lchamda resize qiladi va WebP ga konvert qiladi.
    /// </summary>
    Task<UploadedImage> UploadImageAsync(
        Stream stream,
        string fileName,
        string folder,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Videoni yuklash — originalini saqlaydi.
    /// </summary>
    Task<UploadedFile> UploadVideoAsync(
        Stream stream,
        string fileName,
        string folder,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Faylni object storage dan o'chirish.
    /// </summary>
    Task DeleteAsync(
        string filePath,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Bir nechta faylni bir vaqtda o'chirish (mahsulot o'chirilganda).
    /// </summary>
    Task DeleteManyAsync(
        IEnumerable<string> filePaths,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Storage dagi internal path dan public URL hosil qilish.
    /// </summary>
    string GetPublicUrl(string filePath);
}
```

### `Application/Common/Models/UploadedImage.cs`

```csharp
namespace Gulafshan.Application.Common.Models;

public sealed record UploadedImage(
    string OriginalPath,
    string MediumPath,
    string ThumbnailPath,
    int Width,
    int Height,
    long FileSizeBytes);
```

### `Application/Common/Models/UploadedFile.cs`

```csharp
namespace Gulafshan.Application.Common.Models;

public sealed record UploadedFile(
    string FilePath,
    long FileSizeBytes);
```

### `Application/Common/Constants/MediaLimits.cs`

```csharp
namespace Gulafshan.Application.Common.Constants;

public static class MediaLimits
{
    public const long MaxImageSizeBytes = 10 * 1024 * 1024;     // 10 MB
    public const long MaxVideoSizeBytes = 50 * 1024 * 1024;     // 50 MB
    public const int MaxImagesPerProduct = 10;
    public const int MaxVideosPerProduct = 2;
    public const int MaxVideoDurationSeconds = 60;

    public static readonly string[] AllowedImageContentTypes =
        ["image/jpeg", "image/png", "image/webp"];

    public static readonly string[] AllowedVideoContentTypes =
        ["video/mp4", "video/webm"];

    public static bool IsImage(string contentType) =>
        AllowedImageContentTypes.Contains(contentType);

    public static bool IsVideo(string contentType) =>
        AllowedVideoContentTypes.Contains(contentType);

    public static bool IsSupported(string contentType) =>
        IsImage(contentType) || IsVideo(contentType);
}
```

### `Application/Common/Constants/ImageSizes.cs`

```csharp
namespace Gulafshan.Application.Common.Constants;

public static class ImageSizes
{
    public const int OriginalMaxWidth = 2000;
    public const int OriginalMaxHeight = 2000;

    public const int MediumWidth = 800;
    public const int MediumHeight = 800;

    public const int ThumbWidth = 300;
    public const int ThumbHeight = 300;

    public const int WebPQuality = 80;
}
```

---

## 3-qadam: Domain errors qo'shish

`Domain/Errors/DomainErrors.cs` ichiga `Media` classini qo'sh:

```csharp
public static class Media
{
    public static readonly Error UnsupportedType =
        Error.Validation("Media.UnsupportedType",
            "Faqat JPEG, PNG, WebP rasm va MP4, WebM video formatlar qo'llab-quvvatlanadi.");

    public static readonly Error FileTooLarge =
        Error.Validation("Media.FileTooLarge",
            "Fayl hajmi chegaradan oshdi. Rasm max 10 MB, video max 50 MB.");

    public static readonly Error ImageLimitReached =
        Error.Validation("Media.ImageLimitReached",
            $"Mahsulotga maksimum {MediaLimits.MaxImagesPerProduct} ta rasm qo'shish mumkin.");

    public static readonly Error VideoLimitReached =
        Error.Validation("Media.VideoLimitReached",
            $"Mahsulotga maksimum {MediaLimits.MaxVideosPerProduct} ta video qo'shish mumkin.");

    public static readonly Error NotFound =
        Error.NotFound("Media.NotFound",
            "Media topilmadi.");
}
```

---

## 4-qadam: Infrastructure layer — MinIO implementatsiya

### `Infrastructure/Settings/StorageSettings.cs`

```csharp
namespace Gulafshan.Infrastructure.Settings;

public sealed class StorageSettings
{
    public const string SectionName = "Storage";

    public string Endpoint { get; init; } = "localhost:9000";
    public string AccessKey { get; init; } = string.Empty;
    public string SecretKey { get; init; } = string.Empty;
    public string BucketName { get; init; } = "gulafshan-media";
    public string PublicEndpoint { get; init; } = string.Empty;
    public bool UseSSL { get; init; } = false;
}
```

### `Infrastructure/Storage/MinioStorageService.cs`

Shu faylni yoz. Qoidalar:
- `internal sealed class` — faqat DI orqali ishlaydi
- Constructor injection: `IMinioClient`, `IOptions<StorageSettings>`, `ILogger<MinioStorageService>`
- `UploadImageAsync` ichida SixLabors.ImageSharp ishlatiladi:
  1. `Image.LoadAsync(stream)` bilan rasmni yuklash
  2. Agar original hajmi `OriginalMaxWidth/Height` dan katta bo'lsa, `ResizeMode.Max` bilan kichraytirish
  3. Original ni WebP formatda saqlash: `image.SaveAsWebpAsync(memoryStream, new WebpEncoder { Quality = ImageSizes.WebPQuality })`
  4. Medium versiya: `image.Clone(x => x.Resize(new ResizeOptions { Size = new(MediumWidth, MediumHeight), Mode = ResizeMode.Max }))` — proportional resize
  5. Thumbnail versiya: `image.Clone(x => x.Resize(new ResizeOptions { Size = new(ThumbWidth, ThumbHeight), Mode = ResizeMode.Crop }))` — markazdan kesib olish
  6. Har bir versiyani MinIO ga `PutObjectAsync` bilan yuklash
  7. Path format: `{folder}/{12-char-guid}/original.webp`, `{folder}/{id}/medium.webp`, `{folder}/{id}/thumb.webp`
- `UploadVideoAsync` — videoni resize qilmasdan originalini saqlaydi. Path: `{folder}/{id}/video.mp4`
- `DeleteAsync` — `RemoveObjectAsync` chaqiradi
- `DeleteManyAsync` — `Task.WhenAll` bilan parallel o'chiradi
- `GetPublicUrl` — `{PublicEndpoint}/{BucketName}/{path}` qaytaradi
- Startup da bucket mavjudligini tekshirish: `BucketExistsAsync`, yo'q bo'lsa `MakeBucketAsync`

Muhim: har bir `using var` blokida `MemoryStream` ishlatish. `Image` va `Image.Clone` natijalarini `using` bilan boshqarish. Memory leak bo'lmasligi kerak.

### `Infrastructure/Storage/StorageInitializer.cs`

Startup da bucket yaratadigan hosted service:

```csharp
internal sealed class StorageInitializer(
    IMinioClient minio,
    IOptions<StorageSettings> settings,
    ILogger<StorageInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var bucket = settings.Value.BucketName;
        var exists = await minio.BucketExistsAsync(
            new BucketExistsArgs().WithBucket(bucket), cancellationToken);

        if (!exists)
        {
            await minio.MakeBucketAsync(
                new MakeBucketArgs().WithBucket(bucket), cancellationToken);

            // Public read policy o'rnatish
            var policy = $$"""
            {
                "Version": "2012-10-17",
                "Statement": [{
                    "Effect": "Allow",
                    "Principal": {"AWS": ["*"]},
                    "Action": ["s3:GetObject"],
                    "Resource": ["arn:aws:s3:::{{bucket}}/*"]
                }]
            }
            """;

            await minio.SetPolicyAsync(
                new SetPolicyArgs().WithBucket(bucket).WithPolicy(policy),
                cancellationToken);

            logger.LogInformation("Created bucket {Bucket} with public read policy", bucket);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
```

---

## 5-qadam: DI registration

`Infrastructure/DependencyInjection.cs` ga qo'shish kerak bo'lgan method:

```csharp
private static IServiceCollection AddStorage(
    this IServiceCollection services,
    IConfiguration configuration)
{
    var storageSettings = configuration
        .GetSection(StorageSettings.SectionName)
        .Get<StorageSettings>()!;

    services.Configure<StorageSettings>(
        configuration.GetSection(StorageSettings.SectionName));

    services.AddSingleton<IMinioClient>(_ =>
        new MinioClient()
            .WithEndpoint(storageSettings.Endpoint)
            .WithCredentials(storageSettings.AccessKey, storageSettings.SecretKey)
            .WithSSL(storageSettings.UseSSL)
            .Build());

    services.AddScoped<IStorageService, MinioStorageService>();
    services.AddHostedService<StorageInitializer>();

    return services;
}
```

Bu method ni `AddInfrastructureServices` ichidan chaqir:
```csharp
services
    .AddPersistence(configuration)
    .AddStorage(configuration)    // ← shu
    .AddServices();
```

---

## 6-qadam: Application layer — Feature handlerlar

### `Features/Products/Commands/UploadProductMedia/`

3 ta fayl yarat:

**`UploadProductMediaCommand.cs`**
```csharp
public sealed record UploadProductMediaCommand(
    Guid ProductId,
    Stream FileStream,
    string FileName,
    string ContentType,
    long FileSize) : IRequest<Result<UploadProductMediaResponse>>;

public sealed record UploadProductMediaResponse(
    Guid MediaId,
    string OriginalUrl,
    string? ThumbnailUrl,
    MediaType Type);
```

**`UploadProductMediaCommandValidator.cs`**

FluentValidation bilan:
- `FileSize` > 0
- `ContentType` `MediaLimits.IsSupported()` bo'lishi kerak
- `FileName` bo'sh bo'lmasligi kerak
- Image uchun `FileSize` <= `MaxImageSizeBytes`, Video uchun <= `MaxVideoSizeBytes`

**`UploadProductMediaCommandHandler.cs`**

Handler mantigi:
1. `workContext.RequireStoreIdAsync()` — seller autentifikatsiya
2. Product ni topish: `db.Products.Include(p => p.Media).FirstOrDefaultAsync(p => p.Id == request.ProductId && p.StoreId == storeId)`
3. Product topilmasa → `DomainErrors.Product.NotFound`
4. Content type tekshirish: `MediaLimits.IsImage()` yoki `MediaLimits.IsVideo()`
5. Limit tekshirish: `product.Media.Count(m => m.Type == MediaType.Image) >= MaxImagesPerProduct`
6. `IStorageService.UploadImageAsync()` yoki `UploadVideoAsync()` chaqirish. Folder: `$"products/{product.Id}"`
7. `ProductMedia.CreateImage()` yoki `CreateVideo()` bilan entity yaratish. URL larni `storage.GetPublicUrl()` bilan olish.
8. `db.Add(media)`, `SaveChangesAsync`
9. `Result.Success(new UploadProductMediaResponse(...))` qaytarish

### `Features/Products/Commands/DeleteProductMedia/`

2 ta fayl:

**`DeleteProductMediaCommand.cs`**
```csharp
public sealed record DeleteProductMediaCommand(
    Guid ProductId,
    Guid MediaId) : IRequest<Result>;
```

**`DeleteProductMediaCommandHandler.cs`**

Mantiq:
1. `workContext.RequireStoreIdAsync()`
2. Media ni topish: `db.ProductMedia.Include(m => m.Product).FirstOrDefaultAsync(m => m.Id == request.MediaId && m.Product.StoreId == storeId)`
3. Topilmasa → `DomainErrors.Media.NotFound`
4. Object storage dan o'chirish — OriginalUrl, MediumUrl, ThumbnailUrl lardan path ni ajratib olish va `storage.DeleteManyAsync()` ga berish. URL dan path olish uchun: `new Uri(url).AbsolutePath` dan bucket nomini olib tashlash.
5. `db.Remove(media)`, `SaveChangesAsync`
6. Agar o'chirilgan media `IsPrimary` bo'lsa, qolgan medialardan birinchisini `SetAsPrimary()` qilish

### `Features/Products/Commands/ReorderProductMedia/`

2 ta fayl:

**`ReorderProductMediaCommand.cs`**
```csharp
public sealed record ReorderProductMediaCommand(
    Guid ProductId,
    List<Guid> MediaIds) : IRequest<Result>;
```

**`ReorderProductMediaCommandHandler.cs`**

Mantiq:
1. Store tekshirish
2. `db.ProductMedia.Where(m => m.ProductId == request.ProductId).ToListAsync()`
3. `request.MediaIds` tartibiga qarab har birining `SortOrder` ni yangilash
4. Birinchi element `IsPrimary = true`, qolganlari `false`
5. `SaveChangesAsync`

### `Features/Products/Commands/SetPrimaryMedia/`

**`SetPrimaryMediaCommand.cs`**
```csharp
public sealed record SetPrimaryMediaCommand(
    Guid ProductId,
    Guid MediaId) : IRequest<Result>;
```

Handler: barcha media lardan `RemovePrimary()`, keyin target media ga `SetAsPrimary()`.

---

## 7-qadam: API endpoints

### `Endpoints/Products/ProductMediaEndpoints.cs`

`IEndpoint` pattern bilan 4 ta endpoint:

```csharp
internal sealed class UploadProductMediaEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/products/{productId:guid}/media", async (
            Guid productId,
            IFormFile file,
            ISender sender,
            CancellationToken ct) =>
        {
            using var stream = file.OpenReadStream();

            var command = new UploadProductMediaCommand(
                productId,
                stream,
                file.FileName,
                file.ContentType,
                file.Length);

            var result = await sender.Send(command, ct);

            return result.IsSuccess
                ? Results.Created(
                    $"/api/v1/products/{productId}/media/{result.Value.MediaId}",
                    result.Value)
                : result.Error.ToProblemDetails();
        })
        .WithName("UploadProductMedia")
        .WithTags("Product Media")
        .RequireAuthorization()
        .DisableAntiforgery()
        .Accepts<IFormFile>("multipart/form-data")
        .Produces<UploadProductMediaResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest);
    }
}
```

Qolgan 3 ta endpoint:
- `DELETE /api/v1/products/{productId}/media/{mediaId}` → `DeleteProductMediaCommand`
- `PUT /api/v1/products/{productId}/media/reorder` → `ReorderProductMediaCommand`
- `PUT /api/v1/products/{productId}/media/{mediaId}/primary` → `SetPrimaryMediaCommand`

Barchasi `RequireAuthorization()` bilan.

---

## 8-qadam: EF Configuration

### `Infrastructure/Persistence/Configurations/ProductMediaConfiguration.cs`

```csharp
internal sealed class ProductMediaConfiguration
    : IEntityTypeConfiguration<ProductMedia>
{
    public void Configure(EntityTypeBuilder<ProductMedia> builder)
    {
        builder.ToTable("product_media");

        builder.HasKey(m => m.Id);

        builder.HasOne(m => m.Product)
            .WithMany(p => p.Media)
            .HasForeignKey(m => m.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(m => new { m.ProductId, m.SortOrder });

        builder.HasIndex(m => new { m.ProductId, m.IsPrimary })
            .HasFilter("\"IsPrimary\" = true")
            .IsUnique()
            .HasDatabaseName("ix_product_media_primary_unique");

        builder.Property(m => m.OriginalUrl).HasMaxLength(500);
        builder.Property(m => m.MediumUrl).HasMaxLength(500);
        builder.Property(m => m.ThumbnailUrl).HasMaxLength(500);
        builder.Property(m => m.AltText).HasMaxLength(200);

        builder.Property(m => m.Type)
            .HasConversion<string>()
            .HasMaxLength(10);
    }
}
```

Product entity ga navigatsiya qo'shilganligini tekshir:
```csharp
// Product entity da bo'lishi kerak:
private readonly List<ProductMedia> _media = [];
public IReadOnlyList<ProductMedia> Media => _media.AsReadOnly();
```

DbContext ga DbSet qo'sh:
```csharp
public DbSet<ProductMedia> ProductMedia => Set<ProductMedia>();
```

---

## 9-qadam: appsettings.json ga Storage konfiguratsiyasi qo'shish

```json
{
  "Storage": {
    "Endpoint": "localhost:9000",
    "AccessKey": "gulafshan",
    "SecretKey": "gulafshan_secret_key_minimum_8_chars",
    "BucketName": "gulafshan-media",
    "PublicEndpoint": "http://localhost:9000",
    "UseSSL": false
  }
}
```

---

## 10-qadam: docker-compose.yml ga MinIO qo'shish

Mavjud docker-compose.yml ga shu service ni qo'sh:

```yaml
minio:
  image: minio/minio:latest
  command: server /data --console-address ":9001"
  ports:
    - "9000:9000"
    - "9001:9001"
  environment:
    MINIO_ROOT_USER: gulafshan
    MINIO_ROOT_PASSWORD: gulafshan_secret_key_minimum_8_chars
  volumes:
    - minio_data:/var/lib/minio/data
  restart: unless-stopped
```

`volumes` section ga qo'sh:
```yaml
volumes:
  postgres_data:
  redis_data:
  minio_data:
```

---

## 11-qadam: Migration

```bash
cd src/Gulafshan.API
dotnet ef migrations add AddProductMedia \
  --project ../Gulafshan.Infrastructure \
  --startup-project .
```

---

## Tekshirish ro'yxati

Hammasi tayyor bo'lgandan keyin tekshir:

- [ ] `docker compose up -d` → MinIO, PostgreSQL, Redis ishlayapti
- [ ] `dotnet build` — 0 xato, 0 warning
- [ ] MinIO console ochiladi: `http://localhost:9001` (login: gulafshan / gulafshan_secret_key_minimum_8_chars)
- [ ] Startup da `gulafshan-media` bucket avtomatik yaratildi (logda ko'rinadi)
- [ ] `POST /api/v1/products/{id}/media` bilan JPEG rasm yuklash ishlaydi
- [ ] MinIO da 3 ta fayl paydo bo'ldi: original.webp, medium.webp, thumb.webp
- [ ] Qaytarilgan URL lar brauzerda ochiladi
- [ ] `DELETE` endpoint ishlaganda MinIO dan ham, DB dan ham o'chadi
- [ ] 11-chi rasm yuklashda 400 Bad Request qaytadi (limit)
- [ ] Noto'g'ri format (masalan .exe) yuklashda 400 qaytadi
- [ ] Primary media o'chirilganda keyingisi primary bo'ladi

## Muhim eslatmalar

- `IFormFile` faqat API layer da ishlatiladi. Application layer ga `Stream` beriladi — bu layerlar orasidagi bog'lanishni kamaytiradi
- `using var stream` — stream ni handler ichida ochmaslik, endpoint da ochib berish. Chunki `IFormFile.OpenReadStream()` ASP.NET Core ning ishi
- `MemoryStream` lar `using` bilan boshqarilishi SHART — har bir resize operatsiyasida yangi stream yaratiladi
- MinIO ga yozishda `WithObjectSize(ms.Length)` MAJBURIY — bo'lmasa xato beradi
- WebP encoder ning `Quality = 80` — gul suratlari uchun optimal balans (sifat/hajm)
