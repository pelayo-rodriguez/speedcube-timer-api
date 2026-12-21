using System.Security.Claims;
using SpeedCubeTimerAPI.Service.Users;

namespace SpeedCubeTimerAPI.Infrastructure;

public sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public string Subject => accessor.HttpContext!.User.FindFirstValue("sub")!;
}