using CasaDosSonhos.Api.Controllers;
using CasaDosSonhos.Api.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CasaDosSonhos.Api.Tests;

public class VisitanteControllerTests
{
    [Fact]
    public void GetGeo_RetornaCidadeEstadoPaisDosCabecalhosDaVercel()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["X-Vercel-IP-City"] = "S%C3%A3o%20Paulo";
        httpContext.Request.Headers["X-Vercel-IP-Country-Region"] = "sp";
        httpContext.Request.Headers["X-Vercel-IP-Country"] = "br";

        var controller = new VisitanteController
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };

        var resultado = controller.GetGeo();
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        var dto = Assert.IsType<VisitanteGeoDto>(ok.Value);

        Assert.Equal("São Paulo", dto.UserCity);
        Assert.Equal("SP", dto.UserRegion);
        Assert.Equal("BR", dto.UserCountry);
    }

    [Fact]
    public void GetGeo_SemCabecalhos_RetornaNulos()
    {
        var controller = new VisitanteController
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };

        var resultado = controller.GetGeo();
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        var dto = Assert.IsType<VisitanteGeoDto>(ok.Value);

        Assert.Null(dto.UserCity);
        Assert.Null(dto.UserRegion);
        Assert.Null(dto.UserCountry);
    }
}
