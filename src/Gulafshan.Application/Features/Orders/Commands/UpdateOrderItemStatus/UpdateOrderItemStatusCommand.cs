using ErrorOr;
using Gulafshan.Domain.Enums;
using MediatR;

namespace Gulafshan.Application.Features.Orders.Commands.UpdateOrderItemStatus;

/// <summary>
/// Sotuvchi o'z buyurtma elementining holatini o'zgartiradi
/// (Processing → Shipped → Delivered yoki Cancelled).
/// </summary>
public sealed record UpdateOrderItemStatusCommand(
    Guid OrderItemId,
    OrderItemStatus TargetStatus,
    string? TrackingNumber) : IRequest<ErrorOr<Updated>>;
