using System.Net;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Routing;

namespace Dfe.PlanTech.Web.Middleware;

/// <summary>
/// When enabled via configuration (DefaultLandingPage:Enabled), serves a static 503 page for all
/// requests except health checks, the CMS webhook, robots.txt and static assets.
/// The page does not depend on Contentful, Redis or the database.
/// Requests from DefaultLandingPage:AllowedIps (comma separated IPs/CIDR ranges), or carrying the
/// DefaultLandingPage:BypassToken (via ?landing-bypass=token, then remembered in a cookie), see the real site.
/// </summary>
public class DefaultLandingPageMiddleware
{
    public const string EnabledKey = "DefaultLandingPage:Enabled";
    public const string AllowedIpsKey = "DefaultLandingPage:AllowedIps";
    public const string BypassTokenKey = "DefaultLandingPage:BypassToken";
    public const string BypassParameter = "landing-bypass";
    public const string BypassCookie = "landing-bypass";
    public const string ViewName = "~/Views/DefaultLandingPage/Index.cshtml";

    private static readonly string[] BypassPrefixes =
    [
        "/health",
        "/api/cms/webhook",
        "/robots.txt",
        "/css",
        "/js",
        "/assets",
        "/lib",
    ];

    private readonly RequestDelegate _next;
    private readonly bool _enabled;
    private readonly List<IPNetwork> _allowedNetworks = [];
    private readonly byte[]? _bypassToken;

    public DefaultLandingPageMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        _enabled = configuration.GetValue<bool>(EnabledKey);

        foreach (
            var entry in (configuration[AllowedIpsKey] ?? "").Split(
                ',',
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
            )
        )
        {
            if (IPNetwork.TryParse(entry, out var network))
            {
                _allowedNetworks.Add(network);
            }
            else if (IPAddress.TryParse(entry, out var address))
            {
                _allowedNetworks.Add(new IPNetwork(address, address.GetAddressBytes().Length * 8));
            }
        }

        var token = configuration[BypassTokenKey];
        _bypassToken = string.IsNullOrWhiteSpace(token) ? null : Encoding.UTF8.GetBytes(token);
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (
            !_enabled
            || IsBypassedPath(context.Request.Path)
            || IsAllowedIp(context)
            || HasBypassToken(context)
        )
        {
            await _next(context);
            return;
        }

        context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        context.Response.Headers.CacheControl = "no-store";
        context.Response.Headers.RetryAfter = "3600";

        var executor = context.RequestServices.GetRequiredService<
            IActionResultExecutor<ViewResult>
        >();
        var actionContext = new ActionContext(
            context,
            context.GetRouteData(),
            new ActionDescriptor()
        );
        await executor.ExecuteAsync(actionContext, new ViewResult { ViewName = ViewName });
    }

    private static bool IsBypassedPath(PathString path) =>
        BypassPrefixes.Any(prefix =>
            path.StartsWithSegments(prefix, StringComparison.OrdinalIgnoreCase)
        );

    private bool IsAllowedIp(HttpContext context)
    {
        var ip = context.Connection.RemoteIpAddress;
        if (ip is null || _allowedNetworks.Count == 0)
        {
            return false;
        }

        if (ip.IsIPv4MappedToIPv6)
        {
            ip = ip.MapToIPv4();
        }

        return _allowedNetworks.Any(network => network.Contains(ip));
    }

    private bool HasBypassToken(HttpContext context)
    {
        if (_bypassToken is null)
        {
            return false;
        }

        if (TokenMatches(context.Request.Cookies[BypassCookie]))
        {
            return true;
        }

        var queryToken = context.Request.Query[BypassParameter].ToString();
        if (!TokenMatches(queryToken))
        {
            return false;
        }

        context.Response.Cookies.Append(
            BypassCookie,
            queryToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
            }
        );
        return true;
    }

    private bool TokenMatches(string? candidate) =>
        !string.IsNullOrEmpty(candidate)
        && CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(candidate),
            _bypassToken!
        );
}

public static class DefaultLandingPageMiddlewareExtensions
{
    public static IApplicationBuilder UseDefaultLandingPage(this IApplicationBuilder builder) =>
        builder.UseMiddleware<DefaultLandingPageMiddleware>();
}
