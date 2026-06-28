using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;

namespace Gulafshan.Infrastructure.Notifications;

/// <summary>
/// SignalR ulanishini foydalanuvchi id'siga bog'laydi. Marketplace JWT'da `sub`
/// claim'i <see cref="ClaimTypes.NameIdentifier"/> ga map qilinadi (UserResolver ham
/// shu claim'ni o'qiydi) — Clients.User(userId) shu qiymat bo'yicha yo'naltiradi.
/// </summary>
internal sealed class UserIdProvider : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection)
        => connection.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
}
