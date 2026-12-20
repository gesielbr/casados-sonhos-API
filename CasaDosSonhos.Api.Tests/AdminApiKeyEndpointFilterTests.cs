using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using CasaDosSonhos.Api.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CasaDosSonhos.Api.Tests;

public class AdminApiKeyEndpointFilterTests
{
    [Fact]
    public async Task SemChaveConfigurada_Retorna503()
    {
        var (result, httpContext, nextCalled) = await ExecutarAsync(
            new Dictionary<string, string?>(),
            "qualquer-chave");

        Assert.False(nextCalled);
        await AssertStatusAsync(result, httpContext, StatusCodes.Status503ServiceUnavailable);
    }

    [Fact]
    public async Task SemHeader_Retorna401()
    {
        var (result, httpContext, nextCalled) = await ExecutarAsync(
            new Dictionary<string, string?> { ["ADMIN_API_KEY"] = "chave-certa" },
            null);

        Assert.False(nextCalled);
        await AssertStatusAsync(result, httpContext, StatusCodes.Status401Unauthorized);
    }

    [Fact]
    public async Task HeaderErrado_Retorna401()
    {
        var (result, httpContext, nextCalled) = await ExecutarAsync(
            new Dictionary<string, string?> { ["ADMIN_API_KEY"] = "chave-certa" },
            "chave-errada");

        Assert.False(nextCalled);
        await AssertStatusAsync(result, httpContext, StatusCodes.Status401Unauthorized);
    }

    [Fact]
    public async Task HeaderCerto_ExecutaEndpoint()
    {
        var (result, _, nextCalled) = await ExecutarAsync(
            new Dictionary<string, string?> { ["ADMIN_API_KEY"] = "chave-certa" },
            "chave-certa");

        Assert.True(nextCalled);
        Assert.Equal("ok", result);
    }

    private static async Task<(object? Result, HttpContext HttpContext, bool NextCalled)> ExecutarAsync(
        Dictionary<string, string?> config,
        string? providedKey)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(config)
            .Build();

        var httpContext = new DefaultHttpContext();
        httpContext.Response.Body = new MemoryStream();
        httpContext.RequestServices = new ServiceCollection().AddLogging().AddOptions().BuildServiceProvider();
        if (providedKey is not null)
        {
            httpContext.Request.Headers[AdminApiKeyValidator.HeaderName] = providedKey;
        }

        var context = EndpointFilterInvocationContext.Create(httpContext);
        var nextCalled = false;
        EndpointFilterDelegate next = _ =>
        {
            nextCalled = true;
            return ValueTask.FromResult<object?>("ok");
        };

        var filter = new AdminApiKeyEndpointFilter(configuration);
        var result = await filter.InvokeAsync(context, next);
        return (result, httpContext, nextCalled);
    }

    private static async Task AssertStatusAsync(
        object? result,
        HttpContext httpContext,
        int expectedStatus)
    {
        var httpResult = Assert.IsAssignableFrom<IResult>(result);
        await httpResult.ExecuteAsync(httpContext);
        Assert.Equal(expectedStatus, httpContext.Response.StatusCode);
    }
}
