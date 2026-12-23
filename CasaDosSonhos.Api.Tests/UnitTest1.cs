using System.Net;
using System.Text;
using System.Text.Json;
using CasaDosSonhos.Api.Models;
using CasaDosSonhos.Api.Services;
using Microsoft.Extensions.Configuration;

namespace CasaDosSonhos.Api.Tests;

public class HubSpotServiceTests
{
    [Fact]
    public async Task SincronizarContatoAsync_DeveInterromperQuandoEmailPrincipalForDiferente()
    {
        var handler = new FakeHttpMessageHandler(_ =>
            CriarResposta(HttpStatusCode.OK,
                """
                {
                    "results": [
                        {
                            "id": "123456",
                            "properties": {
                                "email": "outro@example.com"
                            }
                        }
                    ]
                }
                """));

        var service = CriarServico(handler);
        var lead = CriarLead("lead@example.com");

        var excecao = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.SincronizarContatoAsync(lead));

        Assert.Contains("Conflito de identidade", excecao.Message);
        Assert.Single(handler.Requisicoes);
        Assert.Equal(HttpMethod.Post, handler.Requisicoes[0].Method);
    }

    [Fact]
    public async Task SincronizarContatoAsync_DeveAtualizarContatoSemAlterarEmail()
    {
        var handler = new FakeHttpMessageHandler(request =>
        {
            if (request.Method == HttpMethod.Post)
            {
                return CriarResposta(HttpStatusCode.OK,
                    """
                    {
                        "results": [
                            {
                                "id": "123456",
                                "properties": {
                                    "email": "lead@example.com"
                                }
                            }
                        ]
                    }
                    """);
            }

            return CriarResposta(HttpStatusCode.OK,
                """
                {
                    "id": "123456"
                }
                """);
        });

        var service = CriarServico(handler);
        var lead = CriarLead("lead@example.com");

        var contactId = await service.SincronizarContatoAsync(lead);

        Assert.Equal("123456", contactId);
        Assert.Equal(2, handler.Requisicoes.Count);
        Assert.Equal(HttpMethod.Post, handler.Requisicoes[0].Method);
        Assert.Equal(HttpMethod.Patch, handler.Requisicoes[1].Method);

        using var documento = JsonDocument.Parse(
            await handler.Requisicoes[1].Content!.ReadAsStringAsync());

        var propriedades = documento.RootElement.GetProperty("properties");

        Assert.False(propriedades.TryGetProperty("email", out _));
        Assert.Equal("Lead", propriedades.GetProperty("firstname").GetString());
        Assert.Equal("48999999999", propriedades.GetProperty("phone").GetString());
    }

    [Fact]
    public async Task SincronizarContatoAsync_DeveCriarContatoNovoIncluindoEmail()
    {
        var handler = new FakeHttpMessageHandler(request =>
        {
            if (request.Method == HttpMethod.Post &&
                request.RequestUri!.AbsolutePath.EndsWith("/search"))
            {
                return CriarResposta(HttpStatusCode.OK,
                    """
                    {
                        "results": []
                    }
                    """);
            }

            return CriarResposta(HttpStatusCode.Created,
                """
                {
                    "id": "789012"
                }
                """);
        });

        var service = CriarServico(handler);
        var lead = CriarLead("novo@example.com");

        var contactId = await service.SincronizarContatoAsync(lead);

        Assert.Equal("789012", contactId);
        Assert.Equal(2, handler.Requisicoes.Count);
        Assert.All(handler.Requisicoes, request =>
            Assert.Equal(HttpMethod.Post, request.Method));

        using var documento = JsonDocument.Parse(
            await handler.Requisicoes[1].Content!.ReadAsStringAsync());

        var propriedades = documento.RootElement.GetProperty("properties");

        Assert.Equal("novo@example.com", propriedades.GetProperty("email").GetString());
        Assert.Equal("Lead", propriedades.GetProperty("firstname").GetString());
        Assert.Equal("48999999999", propriedades.GetProperty("phone").GetString());
    }

    [Fact]
    public async Task SincronizarContatoAsync_DeveInterromperQuandoEncontrarContatosDuplicados()
    {
        var handler = new FakeHttpMessageHandler(_ =>
            CriarResposta(HttpStatusCode.OK,
                """
                {
                    "results": [
                        {
                            "id": "123456",
                            "properties": {
                                "email": "lead@example.com"
                            }
                        },
                        {
                            "id": "789012",
                            "properties": {
                                "email": "lead@example.com"
                            }
                        }
                    ]
                }
                """));

        var service = CriarServico(handler);
        var lead = CriarLead("lead@example.com");

        var excecao = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.SincronizarContatoAsync(lead));

        Assert.Contains("mais de um contato encontrado", excecao.Message);
        Assert.Single(handler.Requisicoes);
        Assert.Equal(HttpMethod.Post, handler.Requisicoes[0].Method);
    }
    [Fact]
    public async Task CriarNegocioAsync_DeveInterromperQuandoNegocioNaoEstiverAssociadoAoContatoDeOrigem()
    {
        var handler = new FakeHttpMessageHandler(request =>
        {
            if (request.Method == HttpMethod.Post &&
                request.RequestUri!.AbsolutePath.EndsWith("/search"))
            {
                return CriarResposta(HttpStatusCode.OK,
                    """
                    {
                        "results": [
                            {
                                "id": "555555"
                            }
                        ]
                    }
                    """);
            }

            if (request.Method == HttpMethod.Get)
            {
                return CriarResposta(HttpStatusCode.OK,
                    """
                    {
                        "results": [
                            {
                                "toObjectId": "999999"
                            }
                        ]
                    }
                    """);
            }

            return CriarResposta(HttpStatusCode.Created,
                """
                {
                    "id": "777777"
                }
                """);
        });

        var service = CriarServico(handler);

        var lead = new Lead
        {
            Id = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee"),
            Nome = "Lead de Teste",
            Email = "lead@example.com",
            Telefone = "48999999999"
        };

        var excecao = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CriarNegocioAsync(lead, "123456"));

        Assert.Contains("Conflito de associação", excecao.Message);
        Assert.Single(handler.Requisicoes, request =>
            request.Method == HttpMethod.Post);
        Assert.Equal(2, handler.Requisicoes.Count);
        Assert.Equal(HttpMethod.Get, handler.Requisicoes[1].Method);
    }
    [Fact]
    public async Task CriarNegocioAsync_DeveAceitarNegocioAssociadoAoContatoDeOrigemEOutrosContatos()
    {
        var handler = new FakeHttpMessageHandler(request =>
        {
            if (request.Method == HttpMethod.Post &&
                request.RequestUri!.AbsolutePath.EndsWith("/search"))
            {
                return CriarResposta(HttpStatusCode.OK,
                    """
                    {
                        "results": [
                            {
                                "id": "555555"
                            }
                        ]
                    }
                    """);
            }

            if (request.Method == HttpMethod.Get)
            {
                return CriarResposta(HttpStatusCode.OK,
                    """
                    {
                        "results": [
                            {
                                "toObjectId": "123456"
                            },
                            {
                                "toObjectId": "999999"
                            }
                        ]
                    }
                    """);
            }

            return CriarResposta(HttpStatusCode.Created,
                """
                {
                    "id": "777777"
                }
                """);
        });

        var service = CriarServico(handler);

        var lead = new Lead
        {
            Id = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee"),
            Nome = "Lead de Teste",
            Email = "lead@example.com",
            Telefone = "48999999999"
        };

        var negocioId = await service.CriarNegocioAsync(lead, "123456");

        Assert.Equal("555555", negocioId);
        Assert.Equal(2, handler.Requisicoes.Count);
        Assert.Equal(HttpMethod.Post, handler.Requisicoes[0].Method);
        Assert.Equal(HttpMethod.Get, handler.Requisicoes[1].Method);
    }
    [Fact]
    public async Task SincronizarContatoAsync_DeveNormalizarEnumsParaOCrm()
    {
        var handler = new FakeHttpMessageHandler(request =>
        {
            if (request.Method == HttpMethod.Post)
            {
                return CriarResposta(HttpStatusCode.OK,
                    """
                    {
                        "results": [
                            {
                                "id": "123456",
                                "properties": {
                                    "email": "lead@example.com"
                                }
                            }
                        ]
                    }
                    """);
            }

            return CriarResposta(HttpStatusCode.OK,
                """
                {
                    "id": "123456"
                }
                """);
        });

        var service = CriarServico(handler);
        var lead = CriarLead("lead@example.com");
        lead.TipoDeInteresse = "comprar";
        lead.ImovelDeInteresse = "Casa Horizonte";
        lead.FormularioDeOrigem = "imovel";
        lead.OrigemDoLead = "google_organico";
        lead.FaixaDeInvestimento = "1_milhao_a_2_milhoes";

        var contactId = await service.SincronizarContatoAsync(lead);

        Assert.Equal("123456", contactId);

        using var documento = JsonDocument.Parse(
            await handler.Requisicoes[1].Content!.ReadAsStringAsync());

        var propriedades = documento.RootElement.GetProperty("properties");

        Assert.Equal("Comprar imóvel", propriedades.GetProperty("tipo_de_interesse").GetString());
        Assert.Equal("Casa Horizonte", propriedades.GetProperty("imovel_de_interesse").GetString());
        Assert.Equal("pagina_do_imovel", propriedades.GetProperty("formulario_de_origem").GetString());
        Assert.Equal("busca_organica_google", propriedades.GetProperty("origem_do_lead").GetString());
        Assert.Equal("1_milhao_a_2_milhoes", propriedades.GetProperty("faixa_de_investimento").GetString());
    }

    [Fact]
    public async Task SincronizarContatoAsync_DeveOmitirEnumsDesconhecidosEUsarOutrosNaOrigem()
    {
        var handler = new FakeHttpMessageHandler(request =>
        {
            if (request.Method == HttpMethod.Post)
            {
                return CriarResposta(HttpStatusCode.OK,
                    """
                    {
                        "results": [
                            {
                                "id": "123456",
                                "properties": {
                                    "email": "lead@example.com"
                                }
                            }
                        ]
                    }
                    """);
            }

            return CriarResposta(HttpStatusCode.OK,
                """
                {
                    "id": "123456"
                }
                """);
        });

        var service = CriarServico(handler);
        var lead = CriarLead("lead@example.com");
        lead.TipoDeInteresse = "valor_desconhecido";
        lead.FormularioDeOrigem = "desconhecido";
        lead.OrigemDoLead = "whatsapp";
        lead.FaixaDeInvestimento = "faixa_invalida";

        var contactId = await service.SincronizarContatoAsync(lead);

        Assert.Equal("123456", contactId);

        using var documento = JsonDocument.Parse(
            await handler.Requisicoes[1].Content!.ReadAsStringAsync());

        var propriedades = documento.RootElement.GetProperty("properties");

        Assert.False(propriedades.TryGetProperty("tipo_de_interesse", out _));
        Assert.False(propriedades.TryGetProperty("formulario_de_origem", out _));
        Assert.False(propriedades.TryGetProperty("faixa_de_investimento", out _));
        Assert.Equal("outros", propriedades.GetProperty("origem_do_lead").GetString());
    }
    [Fact]
    public async Task CriarNegocioAsync_DeveEnriquecerNegocioComImovelEAtribuicao()
    {
        var handler = new FakeHttpMessageHandler(request =>
        {
            if (request.RequestUri!.AbsolutePath.EndsWith(
                    "/deals/search",
                    StringComparison.Ordinal))
            {
                return CriarResposta(
                    HttpStatusCode.OK,
                    """{"results":[]}""");
            }

            return CriarResposta(
                HttpStatusCode.OK,
                """{"id":"999"}""");
        });

        var service = CriarServico(handler);
        var lead = CriarLead("lead@example.com");
        lead.TipoDeInteresse = "comprar";
        lead.ImovelDeInteresse = "Casa Horizonte";
        lead.FormularioDeOrigem = "imovel";
        lead.OrigemDoLead = "google_ads";
        lead.FaixaDeInvestimento = "1_milhao_a_2_milhoes";
        lead.Canal = "paid_search";
        lead.UtmSource = "google";
        lead.UtmMedium = "cpc";
        lead.UtmCampaign = "casa_horizonte";
        lead.Mensagem = "Quero visitar.";
        lead.PaginaDeOrigem = "https://www.casadossonhosluxo.com.br/imovel/casa-horizonte";
        lead.Referrer = "https://www.google.com.br/";
        lead.VisitorId = "visitor-teste";
        lead.UserCity = "Imbituba";
        lead.UserRegion = "SC";
        lead.UserCountry = "BR";
        lead.CreatedAt = new DateTime(2026, 12, 22, 12, 0, 0, DateTimeKind.Utc);
        lead.Imovel = new Imovel
        {
            Codigo = "CDS-0001",
            Slug = "casa-horizonte",
            Nome = "Casa Horizonte",
            Cidade = "Garopaba",
            Uf = "SC",
            Bairro = "Centro",
            TipoImovel = "casa",
            Preco = 1500000m
        };
        lead.Corretor = new Corretor
        {
            Nome = "Gesiel Souza",
            Creci = "12345", HubspotOwnerId = "777"
        };

        var negocioId = await service.CriarNegocioAsync(lead, "123456");

        Assert.Equal("999", negocioId);

        using var documento = JsonDocument.Parse(
            await handler.Requisicoes[1].Content!.ReadAsStringAsync());
        var propriedades = documento.RootElement.GetProperty("properties");

        Assert.Equal("1500000.00", propriedades.GetProperty("amount").GetString());
        Assert.Equal("1500000.00", propriedades.GetProperty("asking_price").GetString());
        Assert.Equal("online_ads", propriedades.GetProperty("deal_source").GetString());
        Assert.Equal(
            "house",
            propriedades.GetProperty("negotiated_property_type").GetString());

        var dataEsperada = new DateTimeOffset(
                new DateTime(2027, 3, 22, 0, 0, 0, DateTimeKind.Utc))
            .ToUnixTimeMilliseconds()
            .ToString();
        Assert.Equal(dataEsperada, propriedades.GetProperty("closedate").GetString());
        Assert.Equal(
            dataEsperada,
            propriedades.GetProperty("expected_closing_date").GetString());

        var descricao = propriedades.GetProperty("description").GetString();
        Assert.Contains("Corretor respons\u00E1vel: Gesiel Souza", descricao);
        Assert.Contains("UTM campaign: casa_horizonte", descricao);
        Assert.Equal("777", propriedades.GetProperty("hubspot_owner_id").GetString());
        Assert.Equal("newbusiness", propriedades.GetProperty("dealtype").GetString());
        Assert.Contains("Pagina de origem: https://www.casadossonhosluxo.com.br/imovel/casa-horizonte", descricao);
        Assert.Contains("VisitorId: visitor-teste", descricao);
        Assert.Contains("Imbituba", descricao);
        Assert.Contains(
            "https://www.casadossonhosluxo.com.br/imovel/casa-horizonte",
            descricao);
    }

    [Fact]
    public async Task Formulario_CanonicalizaPaginaEEnviaIp()
    {
        var corposFormulario = new List<string>();

        var handler = new FakeHttpMessageHandler(request =>
        {
            var host = request.RequestUri!.Host;
            var path = request.RequestUri.AbsolutePath;

            if (string.Equals(host, "api.hsforms.com", StringComparison.OrdinalIgnoreCase))
            {
                corposFormulario.Add(
                    request.Content!.ReadAsStringAsync().GetAwaiter().GetResult());
                return CriarResposta(HttpStatusCode.OK, "{}");
            }

            if (path.EndsWith("/contacts/search", StringComparison.Ordinal))
            {
                return CriarResposta(HttpStatusCode.OK,
                    """
                    {
                        "results": [
                            {
                                "id": "123456",
                                "properties": {
                                    "email": "lead@example.com",
                                    "hs_lead_status": "NEW"
                                }
                            }
                        ]
                    }
                    """);
            }

            return CriarResposta(HttpStatusCode.OK, """{"id":"123456"}""");
        });

        var service = CriarServicoComFormulario(handler);
        var lead = CriarLead("lead@example.com");
        lead.PaginaDeOrigem =
            "https://casa-dos-sonhos-angular-orca.vercel.app/imovel/casa-horizonte-api?utm_source=google&utm_medium=cpc&utm_campaign=casa_horizonte";
        lead.HubspotUtk = null;

        var contactId = await service.SincronizarContatoAsync(lead, "203.0.113.10");

        Assert.Equal("123456", contactId);
        Assert.Single(corposFormulario);
        Assert.DoesNotContain("vercel.app", corposFormulario[0]);

        using var documento = JsonDocument.Parse(corposFormulario[0]);
        var contexto = documento.RootElement.GetProperty("context");

        Assert.Equal(
            "https://www.casadossonhosluxo.com.br/imovel/casa-horizonte-api?utm_source=google&utm_medium=cpc&utm_campaign=casa_horizonte",
            contexto.GetProperty("pageUri").GetString());
        Assert.Equal("203.0.113.10", contexto.GetProperty("ipAddress").GetString());
        Assert.False(contexto.TryGetProperty("hutk", out _));
    }

    [Fact]
    public async Task Formulario_RepeteSemHutkInvalido()
    {
        var corposFormulario = new List<string>();
        var tentativasFormulario = 0;

        var handler = new FakeHttpMessageHandler(request =>
        {
            var host = request.RequestUri!.Host;
            var path = request.RequestUri.AbsolutePath;

            if (string.Equals(host, "api.hsforms.com", StringComparison.OrdinalIgnoreCase))
            {
                tentativasFormulario++;
                corposFormulario.Add(
                    request.Content!.ReadAsStringAsync().GetAwaiter().GetResult());

                if (tentativasFormulario == 1)
                {
                    return CriarResposta(HttpStatusCode.BadRequest,
                        """{"status":"error","errors":[{"errorType":"INVALID_HUTK"}]}""");
                }

                return CriarResposta(HttpStatusCode.OK, "{}");
            }

            if (path.EndsWith("/contacts/search", StringComparison.Ordinal))
            {
                return CriarResposta(HttpStatusCode.OK,
                    """
                    {
                        "results": [
                            {
                                "id": "123456",
                                "properties": {
                                    "email": "lead@example.com",
                                    "hs_lead_status": "NEW"
                                }
                            }
                        ]
                    }
                    """);
            }

            return CriarResposta(HttpStatusCode.OK, """{"id":"123456"}""");
        });

        var service = CriarServicoComFormulario(handler);
        var lead = CriarLead("lead@example.com");
        lead.PaginaDeOrigem =
            "https://www.casadossonhosluxo.com.br/?utm_source=teste&utm_medium=validacao&utm_campaign=hub_03";
        lead.HubspotUtk = "hutk-invalido-de-teste";

        var contactId = await service.SincronizarContatoAsync(lead);

        Assert.Equal("123456", contactId);
        Assert.Equal(2, tentativasFormulario);
        Assert.Contains("hutk-invalido-de-teste", corposFormulario[0]);

        using var documento = JsonDocument.Parse(corposFormulario[1]);
        var contexto = documento.RootElement.GetProperty("context");

        Assert.False(contexto.TryGetProperty("hutk", out _));
        Assert.Equal(
            "https://www.casadossonhosluxo.com.br/?utm_source=teste&utm_medium=validacao&utm_campaign=hub_03",
            contexto.GetProperty("pageUri").GetString());
    }

    private static HubSpotService CriarServicoComFormulario(FakeHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler);

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["HubSpot:AccessToken"] = "token-falso-de-teste",
                ["HubSpot:PortalId"] = "52396731",
                ["HubSpot:FormId"] = "formulario-teste",
                ["HubSpot:OwnerId"] = "105836953",
                ["HubSpot:SiteUrl"] = "https://www.casadossonhosluxo.com.br"
            })
            .Build();

        return new HubSpotService(httpClient, configuration);
    }

    private static HubSpotService CriarServico(FakeHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler);

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["HubSpot:AccessToken"] = "token-falso-de-teste"
            })
            .Build();

        return new HubSpotService(httpClient, configuration);
    }

    private static Lead CriarLead(string email)
    {
        return new Lead
        {
            Nome = "Lead de Teste",
            Email = email,
            Telefone = "48999999999"
        };
    }

    private static HttpResponseMessage CriarResposta(
        HttpStatusCode statusCode,
        string json)
    {
        return new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
    }

    private sealed class FakeHttpMessageHandler(
        Func<HttpRequestMessage, HttpResponseMessage> responder)
        : HttpMessageHandler
    {
        public List<HttpRequestMessage> Requisicoes { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Requisicoes.Add(request);
            return Task.FromResult(responder(request));
        }
    }
}
