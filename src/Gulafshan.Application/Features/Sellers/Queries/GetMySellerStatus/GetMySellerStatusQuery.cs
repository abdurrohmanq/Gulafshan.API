using ErrorOr;
using Gulafshan.Application.Features.Sellers.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Sellers.Queries.GetMySellerStatus;

/// <summary>Joriy foydalanuvchining sotuvchi arizasi holati (workContext.UserId bo'yicha).</summary>
public sealed record GetMySellerStatusQuery : IRequest<ErrorOr<MySellerStatusModel>>;
