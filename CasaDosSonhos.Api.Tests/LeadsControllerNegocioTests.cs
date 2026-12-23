using System.Net;
using System.Text;
using CasaDosSonhos.Api.Controllers;
using CasaDosSonhos.Api.Data;
using CasaDosSonhos.Api.DTOs;
using CasaDosSonhos.Api.Models;
using CasaDosSonhos.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace CasaDosSonhos.Api.Tests;

public class LeadsControllerNegocioTests
{
    [Fact]
    public async Task Criar_DeveSalvarLeadNegocioLocalEStatusSincronizado()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var context = new AppDbContext(options);

        var corretor = new Corretor
        {
            Nome = "Gesiel Souza",
            Creci = "123456",
            Telefone = "48999999999",
            Email = "gesiel@example.com",
            HubspotOwnerId = "777",
            Ativo = true
        };
        var imovel = new Imovel
        {
            Codigo = "CDS-0001",
            Slug = "casa-horizonte-api",
            Nome = "Casa Horizonte API",
            Bairro = "Centro",
            Cidade = "Garopaba",
            Uf = "SC",
            TipoImovel = "casa",
            Preco = 1500000m,
            DescricaoParagrafo1 = "Descricao de teste.",
            CorretorId = corretor.Id,
            Ativo = true
        };
        var estagio = new EstagioFunil
        {
            Nome = "Novo lead teste",
            Ordem = 1,
            Ativo = true,
            HubspotPipelineId = "default",
            HubspotStageId = "1504084044",
            Probabilidade = 0.10m
        };

        context.Corretores.Add(corretor);
        context.Imoveis.Add(imovel);
        context.EstagiosFunil.Add(estagio);
        await context.SaveChangesAsync();

        var handler = new FakeHttpMessageHandler(request =>
        {
            var path = request.RequestUri!.AbsolutePath;
            if (path.EndsWith("/contacts/search", StringComparison.Ordinal) ||
                path.EndsWith("/deals/search", StringComparison.Ordinal))
            {
                return CriarResposta("""{"results":[]}""");
            }
            if (path.EndsWith("/contacts", StringComparison.Ordinal))
            {
                return CriarResposta("""{"id":"123"}""");
            }
            if (path.EndsWith("/deals", StringComparison.Ordinal))
            {
                return CriarResposta("""{"id":"999"}""");
            }
            return CriarResposta("""{"results":[]}""");
        });

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["HubSpot:AccessToken"] = "token-falso-de-teste"
            })
            .Build();

        var controller = new LeadsController(
            context,
            new HubSpotService(new HttpClient(handler), configuration),
            new LeadAttributionService(context),
            NullLogger<LeadsController>.Instance);

        var dto = new LeadCreateDto(
            Nome: "Pessoa Teste",
            Telefone: "48999999999",
            Email: "pessoa@example.com",
            Mensagem: "Quero visitar.",
            ImovelId: imovel.Id,
            CorretorId: null,
            Canal: "site",
            UtmSource: "google",
            UtmMedium: "cpc",
            UtmCampaign: "casa_horizonte",
            UtmTerm: null,
            UtmContent: null,
            Gclid: "gclid-teste",
            Fbclid: null,
            Fbp: null,
            Fbc: null,
            Gbraid: null,
            Wbraid: null,
            GaClientId: null,
            GaSessionId: null,
            HubspotUtk: "utk-teste",
            ExperimentoId: null,
            Variante: null,
            TipoDeInteresse: "comprar",
            ImovelDeInteresse: "Casa Horizonte API",
            FormularioDeOrigem: "imovel",
            OrigemDoLead: "google_ads",
            FaixaDeInvestimento: null,
            PaginaDeOrigem: "https://www.casadossonhosluxo.com.br/imovel/casa-horizonte-api",
            Referrer: "https://www.google.com.br/",
            VisitorId: "visitor-teste",
            UserCity: "Imbituba",
            UserRegion: "SC",
            UserCountry: "BR",
            ImovelSlug: "casa-horizonte-api",
            Website: null);

        var resultado = await controller.Criar(dto, CancellationToken.None);
        var created = Assert.IsType<CreatedAtActionResult>(resultado.Result);
        var response = Assert.IsType<LeadResponseDto>(created.Value);

        Assert.Equal("Sincronizado", response.HubspotSyncStatus);
        Assert.Equal("123", response.HubspotContactId);
        Assert.Equal("999", response.HubspotDealId);
        Assert.Equal("Imbituba", response.UserCity);
        Assert.Equal("visitor-teste", response.VisitorId);

        var lead = await context.Leads.SingleAsync();
        Assert.Equal(corretor.Id, lead.CorretorId);
        Assert.Equal("https://www.google.com.br/", lead.Referrer);

        var negocio = await context.Negocios.SingleAsync();
        Assert.Equal(lead.Id, negocio.LeadId);
        Assert.Equal(imovel.Id, negocio.ImovelId);
        Assert.Equal(corretor.Id, negocio.CorretorId);
        Assert.NotNull(negocio.EstagioFunilId);
        Assert.Equal(1500000m, negocio.Valor);
        Assert.Equal(1500000m, negocio.ValorSolicitado);
        Assert.Equal(0.10m, negocio.Probabilidade);
        Assert.Equal(150000m, negocio.ValorPonderado);
        Assert.Equal("999", negocio.HubspotDealId);
        Assert.Equal("Sincronizado", negocio.StatusSincronizacao);

        Assert.Equal(2, await context.WebhookLogs.CountAsync());
    }

    [Fact]
    public async Task Modelo_DeveSemearEstagioNovoLead()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var context = new AppDbContext(options);

        await context.Database.EnsureCreatedAsync();

        var estagio = await context.EstagiosFunil
            .SingleAsync(e => e.HubspotStageId == "1504084044");
        Assert.Equal("Novo lead", estagio.Nome);
        Assert.Equal("default", estagio.HubspotPipelineId);
        Assert.Equal(0.10m, estagio.Probabilidade);
        Assert.False(estagio.EhFechado);
        Assert.False(estagio.EhGanho);
    }

    private static HttpResponseMessage CriarResposta(string json)
    {
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
    }

    private sealed class FakeHttpMessageHandler(
        Func<HttpRequestMessage, HttpResponseMessage> responder)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(responder(request));
        }
    }
}
