using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Stores.Commands.DeleteStore;

public sealed record DeleteStoreCommand(Guid Id) : IRequest<ErrorOr<Deleted>>;
