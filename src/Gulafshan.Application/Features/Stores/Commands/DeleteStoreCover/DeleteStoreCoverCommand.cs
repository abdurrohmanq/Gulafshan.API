using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Stores.Commands.DeleteStoreCover;

/// <summary>Do'kon orqa fon (cover) rasmini o'chiradi. Sotuvchi o'z do'koni.</summary>
public sealed record DeleteStoreCoverCommand : IRequest<ErrorOr<Deleted>>;
