using CasaDosSonhos.Api.Controllers;
using CasaDosSonhos.Api.Data;
using CasaDosSonhos.Api.Models;
using CasaDosSonhos.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace CasaDosSonhos.Api.Tests;

public class LeadsControllerDeleteTests
{
    [Fact]
    public async Task Deletar_RemoveLeadENegocio()
    {
        await using var context = CriarContexto();
        var lead = new Lead
        {
            Nome = "Pessoa Teste",
            Telefone = "48999999999",
            Email = "pessoa@example.com"
        };
        var negocio = new Negocio
        {
            LeadId = lead.Id,
            Nome = "Pessoa Teste - Novo lead"
        };
        context.Leads.Add(lead);
        context.Negocios.Add(negocio);
        await context.SaveChangesAsync();

        var resultado = await CriarController(context)
            .Deletar(lead.Id, CancellationToken.None);

        Assert.IsType<NoContentResult>(resultado);
        Assert.Equal(0, await context.Leads.CountAsync());
        Assert.Equal(0, await context.Negocios.CountAsync());
    }

    [Fact]
    public async Task Deletar_Inexistente_Retorna404()
    {
        await using var context = CriarContexto();

        var resultado = await CriarController(context)
            .Deletar(Guid.NewGuid(), CancellationToken.None);

        Assert.IsType<NotFoundResult>(resultado);
    }

    private static AppDbContext CriarContexto()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static LeadsController CriarController(AppDbContext context)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Hub" + "Spot:AccessToken"] = "token-falso-de-teste"
            })
            .Build();

        return new LeadsController(
            context,
            new HubSpotService(new HttpClient(), configuration),
            new LeadAttributionService(context),
            NullLogger<LeadsController>.Instance);
    }
}
