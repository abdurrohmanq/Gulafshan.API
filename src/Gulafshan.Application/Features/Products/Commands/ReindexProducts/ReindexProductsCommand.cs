using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Products.Commands.ReindexProducts;

/// <summary>Qidiruv indeksini qayta yaratadi va barcha mahsulotlarni qayta indexlaydi (admin).</summary>
public sealed record ReindexProductsCommand : IRequest<ErrorOr<Success>>;
