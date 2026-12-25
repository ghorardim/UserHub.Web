using Microsoft.AspNetCore.Identity;
using UserHub.Web.Models;

namespace UserHub.Web.Middleware;

public sealed class ActiveUserMiddleware
{
    private readonly RequestDelegate _next;

    public ActiveUserMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        var path = context.Request.Path;

        if (IsBypassedPath(path) || context.User.Identity?.IsAuthenticated != true)
        {
            await _next(context);
            return;
        }

        var user = await userManager.GetUserAsync(context.User);

        if (user == null || user.Status == UserStatus.Blocked)
        {
            await signInManager.SignOutAsync();
            context.Response.Redirect("/Account/Login");
            return;
        }

        await _next(context);
    }

    private static bool IsBypassedPath(PathString path)
    {
        return path.StartsWithSegments("/Account/Login", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/Account/Register", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/Account/ConfirmEmail", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/Account/Logout", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/Home/Error", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/lib", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/css", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/js", StringComparison.OrdinalIgnoreCase);
    }
}