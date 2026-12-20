using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace CasaDosSonhos.Api.Security;

public sealed class AdminApiKeyEndpointFilter(IConfiguration configuration) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var validation = AdminApiKeyValidator.Validate(
            configuration,
            context.HttpContext.Request.Headers[AdminApiKeyValidator.HeaderName].ToString());

        if (validation == AdminApiKeyValidationResult.MissingConfiguration)
        {
            return Results.Json(
                new { erro = "Acesso administrativo nao configurado." },
                statusCode: StatusCodes.Status503ServiceUnavailable);
        }

        if (validation == AdminApiKeyValidationResult.Invalid)
        {
            return Results.Json(
                new { erro = "Nao autorizado." },
                statusCode: StatusCodes.Status401Unauthorized);
        }

        return await next(context);
    }
}
