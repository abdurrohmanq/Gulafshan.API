using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;

namespace Gulafshan.Application.Features.Products.Commands.ReindexProducts;

internal sealed class ReindexProductsCommandHandler(
    IWorkContext workContext,
    IProductSearchAdmin searchAdmin)
    : IRequestHandler<ReindexProductsCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(
        ReindexProductsCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        await searchAdmin.ReindexAllAsync(cancellationToken);
        return Result.Success;
    }
}
