using System.Net;
using Dfe.PlanTech.Web.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace Dfe.PlanTech.Web.UnitTests.Middleware;

public class DefaultLandingPageMiddlewareTests
{
    private readonly IActionResultExecutor<ViewResult> _executor = Substitute.For<
        IActionResultExecutor<ViewResult>
    >();
    private bool _nextCalled;

    private DefaultLandingPageMiddleware CreateMiddleware(Dictionary<string, string?> settings) =>
        new(
            _ =>
            {
                _nextCalled = true;
                return Task.CompletedTask;
            },
            new ConfigurationBuilder().AddInMemoryCollection(settings).Build()
        );

    private DefaultHttpContext CreateContext(string path, string? ip = "203.0.113.5")
    {
        var services = new ServiceCollection().AddSingleton(_executor).BuildServiceProvider();
        var context = new DefaultHttpContext { RequestServices = services };
        context.Request.Path = path;
        context.Connection.RemoteIpAddress = ip is null ? null : IPAddress.Parse(ip);
        return context;
    }

    private static Dictionary<string, string?> Enabled(string? ips = null, string? token = null) =>
        new()
        {
            [DefaultLandingPageMiddleware.EnabledKey] = "true",
            [DefaultLandingPageMiddleware.AllowedIpsKey] = ips,
            [DefaultLandingPageMiddleware.BypassTokenKey] = token,
        };

    [Fact]
    public async Task Disabled_Passes_Through()
    {
        var middleware = CreateMiddleware(
            new() { [DefaultLandingPageMiddleware.EnabledKey] = "false" }
        );

        await middleware.InvokeAsync(CreateContext("/"));

        Assert.True(_nextCalled);
    }

    [Fact]
    public async Task Enabled_Returns_503_View_With_NoStore()
    {
        var context = CreateContext("/");

        await CreateMiddleware(Enabled()).InvokeAsync(context);

        Assert.False(_nextCalled);
        Assert.Equal(503, context.Response.StatusCode);
        Assert.Equal("no-store", context.Response.Headers.CacheControl.ToString());
        await _executor
            .Received(1)
            .ExecuteAsync(
                Arg.Any<ActionContext>(),
                Arg.Is<ViewResult>(v => v.ViewName == DefaultLandingPageMiddleware.ViewName)
            );
    }

    [Theory]
    [InlineData("/health")]
    [InlineData("/api/cms/webhook")]
    [InlineData("/robots.txt")]
    [InlineData("/css/application.css")]
    public async Task Enabled_Bypasses_Excluded_Paths(string path)
    {
        await CreateMiddleware(Enabled()).InvokeAsync(CreateContext(path));

        Assert.True(_nextCalled);
    }

    [Theory]
    [InlineData("203.0.113.5", "203.0.113.5", true)]
    [InlineData("203.0.113.5", "10.0.0.1, 203.0.113.0/24", true)]
    [InlineData("203.0.113.5", "198.51.100.1", false)]
    [InlineData("::ffff:203.0.113.5", "203.0.113.5", true)]
    public async Task Enabled_Allows_Listed_Ips(string clientIp, string allowed, bool expectPass)
    {
        await CreateMiddleware(Enabled(ips: allowed)).InvokeAsync(CreateContext("/", clientIp));

        Assert.Equal(expectPass, _nextCalled);
    }

    [Fact]
    public async Task Enabled_Allows_Correct_Token_Query_And_Sets_Cookie()
    {
        var context = CreateContext("/");
        context.Request.QueryString = new QueryString("?landing-bypass=secret");

        await CreateMiddleware(Enabled(token: "secret")).InvokeAsync(context);

        Assert.True(_nextCalled);
        Assert.Contains("landing-bypass=secret", context.Response.Headers.SetCookie.ToString());
    }

    [Fact]
    public async Task Enabled_Allows_Correct_Token_Cookie()
    {
        var context = CreateContext("/");
        context.Request.Headers.Cookie = "landing-bypass=secret";

        await CreateMiddleware(Enabled(token: "secret")).InvokeAsync(context);

        Assert.True(_nextCalled);
    }

    [Fact]
    public async Task Enabled_Rejects_Wrong_Token()
    {
        var context = CreateContext("/");
        context.Request.QueryString = new QueryString("?landing-bypass=wrong");

        await CreateMiddleware(Enabled(token: "secret")).InvokeAsync(context);

        Assert.False(_nextCalled);
        Assert.Equal(503, context.Response.StatusCode);
    }

    [Fact]
    public async Task Enabled_With_No_Token_Configured_Ignores_Empty_Token()
    {
        var context = CreateContext("/");
        context.Request.QueryString = new QueryString("?landing-bypass=");

        await CreateMiddleware(Enabled()).InvokeAsync(context);

        Assert.False(_nextCalled);
    }
}
