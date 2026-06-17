using System.Security.Claims;
using CycleCare.Application.Common;
using CycleCare.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace CycleCare.Infrastructure.Security;

/// <summary>Reads the authenticated user's id from the JWT claims — never from request input.</summary>
public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _accessor;

    public CurrentUserService(IHttpContextAccessor accessor) => _accessor = accessor;

    public Guid? UserId
    {
        get
        {
            var value = _accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier)
                        ?? _accessor.HttpContext?.User.FindFirstValue("sub");
            return Guid.TryParse(value, out var id) ? id : null;
        }
    }

    public Guid GetRequiredUserId() =>
        UserId ?? throw new UnauthorizedException("Not authenticated.");
}
