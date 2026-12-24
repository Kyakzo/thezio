using System.Security.Claims;
using Thezio.Application.DTOs;
using Thezio.Domain.Enums;

namespace Thezio.Web.Infrastructure;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user) =>
        int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? throw new InvalidOperationException("User is not signed in."));

    public static UserRole GetRole(this ClaimsPrincipal user) =>
        Enum.Parse<UserRole>(user.FindFirstValue(ClaimTypes.Role) ?? nameof(UserRole.Student));

    public static Actor ToActor(this ClaimsPrincipal user) => new(user.GetUserId(), user.GetRole());

    public static ClaimsPrincipal ToPrincipal(this AuthenticatedUserDto dto, string scheme)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, dto.UserId.ToString()),
            new Claim(ClaimTypes.Name, dto.FullName),
            new Claim(ClaimTypes.Email, dto.Email),
            new Claim(ClaimTypes.Role, dto.Role.ToString())
        };
        return new ClaimsPrincipal(new ClaimsIdentity(claims, scheme));
    }
}
