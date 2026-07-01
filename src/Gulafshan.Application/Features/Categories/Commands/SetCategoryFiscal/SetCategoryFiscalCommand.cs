using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Categories.Commands.SetCategoryFiscal;

/// <summary>Kategoriyaning fiskal ma'lumotlarini (Payme cheki uchun) o'rnatadi. Odatda barg kategoriyaga.</summary>
public sealed record SetCategoryFiscalCommand(
    Guid Id,
    string? MxikCode,
    string? PackageCode,
    decimal? VatPercent) : IRequest<ErrorOr<Updated>>;
