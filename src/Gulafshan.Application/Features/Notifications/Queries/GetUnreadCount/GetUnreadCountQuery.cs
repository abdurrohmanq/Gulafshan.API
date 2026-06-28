using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Notifications.Queries.GetUnreadCount;

/// <summary>Joriy foydalanuvchining o'qilmagan bildirishnomalari soni (badge uchun).</summary>
public sealed record GetUnreadCountQuery : IRequest<ErrorOr<int>>;
