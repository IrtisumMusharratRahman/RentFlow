using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using RentFlow.Api.Common;
using RentFlow.Api.Data;
using RentFlow.Api.Entities;
using RentFlow.Api.Services;

namespace RentFlow.Api.Middleware;

public class OrgContextMiddleware
{
    private readonly RequestDelegate _next;

    public OrgContextMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        if (path.StartsWith("/health", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        var authenticated = context.User.Identity?.IsAuthenticated == true;
        if (!authenticated)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        var current = context.RequestServices.GetRequiredService<CurrentContextService>();
        var db = context.RequestServices.GetRequiredService<AppDbContext>();

        var sub = context.User.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? context.User.FindFirstValue("sub");
        if (string.IsNullOrEmpty(sub))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        var user = await db.Users.FirstOrDefaultAsync(u => u.Auth0Id == sub);
        if (user is null)
        {
            user = new User
            {
                Auth0Id = sub,
                Email = context.User.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
                DisplayName = context.User.FindFirstValue("name")
                              ?? context.User.FindFirstValue(ClaimTypes.Name)
                              ?? string.Empty
            };
            db.Users.Add(user);
            await db.SaveChangesAsync();
        }

        current.SetUser(user.Id);

        var hasOrgHeader = context.Request.Headers.TryGetValue("X-Org-Id", out var orgHeaderValues)
                           && !string.IsNullOrWhiteSpace(orgHeaderValues.ToString());

        if (!hasOrgHeader)
        {
            var normalizedPath = path.TrimEnd('/');
            if (!normalizedPath.Equals("/api/me", StringComparison.OrdinalIgnoreCase)
                && !normalizedPath.Equals("/api/organizations", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsJsonAsync(new
                {
                    error = new { code = "ORG_REQUIRED", message = "X-Org-Id header is required" }
                });
                return;
            }

            await _next(context);
            return;
        }

        if (!Guid.TryParse(orgHeaderValues.ToString(), out var orgId))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new
            {
                error = new { code = "INVALID_ORG", message = "X-Org-Id is not a valid UUID" }
            });
            return;
        }

        var membership = await db.OrganizationMembers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(m => m.UserId == user.Id && m.OrgId == orgId && m.DeletedAt == null);

        if (membership is null)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new
            {
                error = new { code = "NOT_MEMBER", message = "User is not a member of the specified org" }
            });
            return;
        }

        current.SetOrg(orgId, membership.Role);
        await _next(context);
    }
}
