using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using CasaDosSonhos.Api.Models;

namespace CasaDosSonhos.Api.Services;

public class HubSpotService
{
    private readonly HttpClient _httpClient;
    private readonly string? _accessToken;

    public HubSpotService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;

        _accessToken = configuration["HubSpot:AccessToken"]
            ?? configuration["HUBSPOT_ACCESS_TOKEN"];

        _httpClient.BaseAddress = new Uri("https://api.hubapi.com");

        if (!string.IsNullOrWhiteSpace(_accessToken))
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);
        }
    }

    private void GarantirTokenConfigurado()
    {
        if (string.IsNullOrWhiteSpace(_accessToken))
        {
            throw new InvalidOperationException(
                "Token de acesso do HubSpot não configurado (defina HubSpot:AccessToken ou HUBSPOT_ACCESS_TOKEN).");
        }
    }

    public async Task<string> SincronizarContatoAsync(
        Lead lead,
        CancellationToken cancellationToken = default)
    {
        GarantirTokenConfigurado();

        if (string.IsNullOrWhiteSpace(lead.Email))
            throw new InvalidOperationException("O lead precisa ter e-mail.");

        var partesNome = lead.Nome
            .Trim()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var propriedades = new Dictionary<string, string>
        {
            ["email"] = lead.Email.Trim(),
            ["firstname"] = partesNome[0],
            ["phone"] = lead.Telefone
        };

        if (partesNome.Length > 1)
            propriedades["lastname"] = string.Join(" ", partesNome.Skip(1));

        AdicionarSePreenchido(propriedades, "tipo_de_interesse", lead.TipoDeInteresse);
        AdicionarSePreenchido(propriedades, "imovel_de_interesse", lead.ImovelDeInteresse);
        AdicionarSePreenchido(propriedades, "formulario_de_origem", lead.FormularioDeOrigem);
        AdicionarSePreenchido(propriedades, "origem_do_lead", lead.OrigemDoLead);
        AdicionarSePreenchido(propriedades, "faixa_de_investimento", lead.FaixaDeInvestimento);

        var busca = new
        {
            filterGroups = new[]
            {
                new
                {
                    filters = new[]
                    {
                        new
                        {
                            propertyName = "email",
                            @operator = "EQ",
                            value = lead.Email.Trim()
                        }
                    }
                }
            },
            limit = 1
        };

        using var respostaBusca = await _httpClient.PostAsJsonAsync(
            "/crm/v3/objects/contacts/search",
            busca,
            cancellationToken);

        var conteudoBusca = await respostaBusca.Content.ReadAsStringAsync(cancellationToken);

        Console.WriteLine($"[HubSpot] E-mail pesquisado: {lead.Email.Trim()}");
        Console.WriteLine($"[HubSpot] Resposta da busca: {conteudoBusca}");

        if (!respostaBusca.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Erro ao buscar contato no HubSpot: {conteudoBusca}");
        }

        using var documento = JsonDocument.Parse(conteudoBusca);

        var resultados = documento.RootElement.GetProperty("results");

        HttpResponseMessage resposta;

        if (resultados.GetArrayLength() > 0)
        {
            var contactId = resultados[0].GetProperty("id").GetString();

            resposta = await _httpClient.PatchAsJsonAsync(
                $"/crm/v3/objects/contacts/{contactId}",
                new { properties = propriedades },
                cancellationToken);
        }
        else
        {
            resposta = await _httpClient.PostAsJsonAsync(
                "/crm/v3/objects/contacts",
                new { properties = propriedades },
                cancellationToken);
        }

        using (resposta)
        {
            var conteudo = await resposta.Content.ReadAsStringAsync(cancellationToken);

            if (!resposta.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Erro ao sincronizar contato no HubSpot: {conteudo}");
            }

            using var documentoContato = JsonDocument.Parse(conteudo);

            return documentoContato.RootElement
                .GetProperty("id")
                .GetString()!;
        }
    }

    private async Task<string?> BuscarNegocioPorLeadIdAsync(
        Guid leadId,
        CancellationToken cancellationToken = default)
    {
        GarantirTokenConfigurado();

        var busca = new
        {
            filterGroups = new[]
            {
                new
                {
                    filters = new[]
                    {
                        new
                        {
                            propertyName = "id_do_lead_casa_dos_sonhos",
                            @operator = "EQ",
                            value = leadId.ToString()
                        }
                    }
                }
            },
            limit = 1
        };

        using var resposta = await _httpClient.PostAsJsonAsync(
            "/crm/v3/objects/deals/search",
            busca,
            cancellationToken);

        var conteudo = await resposta.Content.ReadAsStringAsync(cancellationToken);

        if (!resposta.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Erro ao buscar negócio no HubSpot: {conteudo}");
        }

        using var documento = JsonDocument.Parse(conteudo);

        var resultados = documento.RootElement.GetProperty("results");

        if (resultados.GetArrayLength() == 0)
            return null;

        return resultados[0].GetProperty("id").GetString();
    }

    public async Task<string> CriarNegocioAsync(
        Lead lead,
        string contactId,
        CancellationToken cancellationToken = default)
    {
        GarantirTokenConfigurado();

        var negocioExistente = await BuscarNegocioPorLeadIdAsync(
            lead.Id,
            cancellationToken);

        if (negocioExistente is not null)
            return negocioExistente;

        var identificador = !string.IsNullOrWhiteSpace(lead.ImovelDeInteresse)
            ? lead.ImovelDeInteresse
            : lead.TipoDeInteresse ?? "Novo lead";

        var dealName = $"{lead.Nome.Trim()} - {identificador}";

        var propriedades = new Dictionary<string, string>
        {
            ["dealname"] = dealName,
            ["pipeline"] = "default",
            ["dealstage"] = "1504084044",
            ["id_do_lead_casa_dos_sonhos"] = lead.Id.ToString()
        };

        var negocio = new
        {
            properties = propriedades,
            associations = new[]
            {
                new
                {
                    to = new { id = contactId },
                    types = new[]
                    {
                        new
                        {
                            associationCategory = "HUBSPOT_DEFINED",
                            associationTypeId = 3
                        }
                    }
                }
            }
        };

        using var resposta = await _httpClient.PostAsJsonAsync(
            "/crm/v3/objects/deals",
            negocio,
            cancellationToken);

        var conteudo = await resposta.Content.ReadAsStringAsync(cancellationToken);

        if (!resposta.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Erro ao criar negócio no HubSpot: {conteudo}");
        }

        using var documento = JsonDocument.Parse(conteudo);

        return documento.RootElement
            .GetProperty("id")
            .GetString()!;
    }

    private static void AdicionarSePreenchido(
        Dictionary<string, string> propriedades,
        string chave,
        string? valor)
    {
        if (!string.IsNullOrWhiteSpace(valor))
            propriedades[chave] = valor;
    }
}