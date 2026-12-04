using System.Security.Claims;
using CinemaGoEF.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace CinemaGoEF.Web.Security;

public class CustomCookieAuthenticationEvents : CookieAuthenticationEvents
{
    private readonly IUserService _userService;

    public CustomCookieAuthenticationEvents(IUserService userService)
    {
        _userService = userService;
    }

    public override async Task ValidatePrincipal(
        CookieValidatePrincipalContext context)
    {
        string? userIdValue = context.Principal?
            .FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdValue, out int userId))
        {
            context.RejectPrincipal();

            await context.HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return;
        }

        var user = await _userService.GetUserById(userId);

        string? cookieRole = context.Principal?
            .FindFirst(ClaimTypes.Role)?.Value;

        if (user == null || cookieRole != user.Role.ToString())
        {
            context.RejectPrincipal();

            await context.HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}