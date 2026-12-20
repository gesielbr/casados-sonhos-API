using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;

namespace CasaDosSonhos.Api.Security;

public sealed class AdminApiKeyFilter(IConfiguration configuration) : IAsyncActionFilter
{
    public const string HeaderName = AdminApiKeyValidator.HeaderName;

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        var validation = AdminApiKeyValidator.Validate(
            configuration,
            context.HttpContext.Request.Headers[HeaderName].ToString());

        if (validation == AdminApiKeyValidationResult.MissingConfiguration)
        {
            context.Result = new ObjectResult(new
            {
                erro = "Leitura administrativa de leads nao configurada."
            })
            {
                StatusCode = StatusCodes.Status503ServiceUnavailable
            };
            return;
        }

        if (validation == AdminApiKeyValidationResult.Invalid)
        {
            context.Result = new ObjectResult(new
            {
                erro = "Nao autorizado."
            })
            {
                StatusCode = StatusCodes.Status401Unauthorized
            };
            return;
        }

        await next();
    }
}
