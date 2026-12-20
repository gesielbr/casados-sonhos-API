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