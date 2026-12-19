using System.Collections.Generic;
using System.Threading.Tasks;
using CasaDosSonhos.Api.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace CasaDosSonhos.Api.Tests;

public class AdminApiKeyFilterTests
{
    [Fact]
    public async Task SemChaveConfigurada_Retorna503ENaoExecutaAction()
    {
        var (context, nextCalled) = await ExecutarAsync(
            new Dictionary<string, string?>(),
            "qualquer-chave");

        var result = Assert.IsType<ObjectResult>(context.Result);
        Assert.Equal(StatusCodes.Status503ServiceUnavailable, result.StatusCode);
        Assert.False(nextCalled);
    }

    [Fact]
    public async Task SemHeader_Retorna401ENaoExecutaAction()
    {
        var (context, nextCalled) = await ExecutarAsync(
            new Dictionary<string, string?> { ["ADMIN_API_KEY"] = "chave-certa" },
            null);

        var result = Assert.IsType<ObjectResult>(context.Result);
        Assert.Equal(StatusCodes.Status401Unauthorized, result.StatusCode);
        Assert.False(nextCalled);
    }

    [Fact]
    public async Task HeaderErrado_Retorna401ENaoExecutaAction()
    {
        var (context, nextCalled) = await ExecutarAsync(
            new Dictionary<string, string?> { ["ADMIN_API_KEY"] = "chave-certa" },
            "chave-errada");

        var result = Assert.IsType<ObjectResult>(context.Result);
        Assert.Equal(StatusCodes.Status401Unauthorized, result.StatusCode);
        Assert.False(nextCalled);
    }

    [Fact]
    public async Task HeaderCerto_ExecutaAction()
    {
        var (context, nextCalled) = await ExecutarAsync(
            new Dictionary<string, string?> { ["ADMIN_API_KEY"] = "chave-certa" },
            "chave-certa");

        Assert.Null(context.Result);
        Assert.True(nextCalled);
    }

    private static async Task<(ActionExecutingContext Context, bool NextCalled)> ExecutarAsync(
        Dictionary<string, string?> config,
        string? providedKey)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(config)
            .Build();

        var httpContext = new DefaultHttpContext();
        if (providedKey is not null)
        {
            httpContext.Request.Headers[AdminApiKeyFilter.HeaderName] = providedKey;
        }

        var actionContext = new ActionContext(
            httpContext,
            new RouteData(),
            new ActionDescriptor());

        var context = new ActionExecutingContext(
            actionContext,
            new List<IFilterMetadata>(),
            new Dictionary<string, object?>(),
            new object());

        var nextCalled = false;
        ActionExecutionDelegate next = () =>
        {
            nextCalled = true;
            return Task.FromResult(new ActionExecutedContext(
                actionContext,
                new List<IFilterMetadata>(),
                new object()));
        };

        var filter = new AdminApiKeyFilter(configuration);
        await filter.OnActionExecutionAsync(context, next);

        return (context, nextCalled);
    }
}
