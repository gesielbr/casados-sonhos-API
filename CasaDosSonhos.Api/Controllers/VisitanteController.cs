using CasaDosSonhos.Api.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CasaDosSonhos.Api.Controllers;

[ApiController]
[Route("api/visitante")]
public class VisitanteController : ControllerBase
{
    [HttpGet("geo")]
    public ActionResult<VisitanteGeoDto> GetGeo()
    {
        var cidade = Normalizar(Request.Headers["X-Vercel-IP-City"].FirstOrDefault(), decodificar: true);
        var estado = Normalizar(Request.Headers["X-Vercel-IP-Country-Region"].FirstOrDefault())?.ToUpperInvariant();
        var pais = Normalizar(Request.Headers["X-Vercel-IP-Country"].FirstOrDefault())?.ToUpperInvariant();

        return Ok(new VisitanteGeoDto(cidade, estado, pais));
    }

    private static string? Normalizar(string? valor, bool decodificar = false)
    {
        if (string.IsNullOrWhiteSpace(valor)) return null;

        var texto = valor.Trim();
        if (decodificar) texto = Uri.UnescapeDataString(texto);

        return string.IsNullOrWhiteSpace(texto) ? null : texto;
    }
}
