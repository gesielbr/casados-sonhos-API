using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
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

        var emailLead = lead.Email.Trim();

        var partesNome = (lead.Nome ?? string.Empty)
            .Trim()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (partesNome.Length == 0)
            throw new InvalidOperationException("O lead precisa ter nome.");

        // Propriedades que podem ser atualizadas sem alterar o e-mail principal.
        var propriedades = new Dictionary<string, string>
        {
            ["firstname"] = partesNome[0]
        };

        if (!string.IsNullOrWhiteSpace(lead.Telefone))
            propriedades["phone"] = lead.Telefone;

        if (partesNome.Length > 1)
            propriedades["lastname"] = string.Join(" ", partesNome.Skip(1));

        AdicionarSePreenchido(propriedades, "tipo_de_interesse", NormalizarTipoDeInteresse(lead.TipoDeInteresse));
        AdicionarSePreenchido(propriedades, "imovel_de_interesse", lead.ImovelDeInteresse);
        AdicionarSePreenchido(propriedades, "formulario_de_origem", NormalizarFormularioDeOrigem(lead.FormularioDeOrigem));
        AdicionarSePreenchido(propriedades, "origem_do_lead", NormalizarOrigemDoLead(lead.OrigemDoLead));
        AdicionarSePreenchido(propriedades, "faixa_de_investimento", NormalizarFaixaDeInvestimento(lead.FaixaDeInvestimento));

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
                            value = emailLead
                        }
                    }
                }
            },
            properties = new[] { "email" },
            limit = 100
        };

        using var respostaBusca = await _httpClient.PostAsJsonAsync(
            "/crm/v3/objects/contacts/search",
            busca,
            cancellationToken);

        var conteudoBusca = await respostaBusca.Content.ReadAsStringAsync(cancellationToken);


        if (!respostaBusca.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Falha ao buscar contato no HubSpot. HTTP {(int)respostaBusca.StatusCode}.");
        }

        using var documento = JsonDocument.Parse(conteudoBusca);
        var raizBusca = documento.RootElement;
        var resultados = raizBusca.GetProperty("results");

        if (raizBusca.TryGetProperty("paging", out var pagingBusca) &&
            pagingBusca.TryGetProperty("next", out _))
        {
            throw new InvalidOperationException(
                "A busca de contatos retornou mais de uma página. Sincronização interrompida para evitar resultados incompletos.");
        }

        if (resultados.GetArrayLength() > 1)
        {
            throw new InvalidOperationException(
                "Busca ambígua no HubSpot: mais de um contato encontrado. Sincronização interrompida.");
        }

        HttpResponseMessage resposta;

        if (resultados.GetArrayLength() == 1)
        {
            var contato = resultados[0];

            var contactId = contato.GetProperty("id").GetString()
                ?? throw new InvalidOperationException("Contato retornado sem ID.");

            var emailPrincipal = contato
                .GetProperty("properties")
                .TryGetProperty("email", out var emailProperty)
                    ? emailProperty.GetString()
                    : null;

            if (string.IsNullOrWhiteSpace(emailPrincipal) ||
                !string.Equals(
                    emailPrincipal.Trim(),
                    emailLead,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Conflito de identidade no HubSpot. O e-mail pesquisado não corresponde ao e-mail principal do contato. Nenhuma alteração foi realizada.");
            }

            // Não enviar a propriedade "email" no PATCH.
            resposta = await _httpClient.PatchAsJsonAsync(
                $"/crm/v3/objects/contacts/{contactId}",
                new { properties = propriedades },
                cancellationToken);
        }
        else
        {
            // Nenhum contato encontrado: criar um novo.
            var propriedadesNovoContato = new Dictionary<string, string>(propriedades)
            {
                ["email"] = emailLead
            };

            resposta = await _httpClient.PostAsJsonAsync(
                "/crm/v3/objects/contacts",
                new { properties = propriedadesNovoContato },
                cancellationToken);
        }

        using (resposta)
        {
            var conteudo = await resposta.Content.ReadAsStringAsync(cancellationToken);

            if (!resposta.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Falha ao sincronizar contato no HubSpot. HTTP {(int)resposta.StatusCode}.");
            }

            using var documentoContato = JsonDocument.Parse(conteudo);

            return documentoContato.RootElement
                .GetProperty("id")
                .GetString()!;
        }
    }

    private async Task<string?> BuscarNegocioPorLeadIdAsync(
        Guid leadId,
        string contactId,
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
            limit = 100
        };

        using var respostaBusca = await _httpClient.PostAsJsonAsync(
            "/crm/v3/objects/deals/search",
            busca,
            cancellationToken);

        var conteudoBusca = await respostaBusca.Content.ReadAsStringAsync(cancellationToken);

        if (!respostaBusca.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Falha ao buscar negócio no HubSpot. HTTP {(int)respostaBusca.StatusCode}.");
        }

        using var documentoBusca = JsonDocument.Parse(conteudoBusca);
        var raizBusca = documentoBusca.RootElement;
        var resultados = raizBusca.GetProperty("results");

        if (raizBusca.TryGetProperty("paging", out var pagingBusca) &&
            pagingBusca.TryGetProperty("next", out _))
        {
            throw new InvalidOperationException(
                "A busca de negócios retornou mais de uma página. Reutilização interrompida para evitar resultados incompletos.");
        }

        if (resultados.GetArrayLength() == 0)
            return null;

        if (resultados.GetArrayLength() > 1)
        {
            throw new InvalidOperationException(
                "Mais de um negócio encontrado para o lead. Reutilização interrompida para evitar associação incorreta.");
        }

        var dealId = resultados[0].GetProperty("id").GetString()
            ?? throw new InvalidOperationException(
                "Negócio retornado pelo HubSpot sem ID.");

        // Consulta todos os contatos associados ao negócio pela API v4.
        var contatosAssociados = new HashSet<string>(StringComparer.Ordinal);
        string? after = null;

        do
        {
            var url =
                $"/crm/v4/objects/deals/{dealId}/associations/contacts?limit=500";

            if (!string.IsNullOrWhiteSpace(after))
                url += $"&after={Uri.EscapeDataString(after)}";

            using var respostaAssociacoes = await _httpClient.GetAsync(
                url,
                cancellationToken);

            var conteudoAssociacoes =
                await respostaAssociacoes.Content.ReadAsStringAsync(cancellationToken);

            if (!respostaAssociacoes.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Falha ao consultar associações do negócio no HubSpot. HTTP {(int)respostaAssociacoes.StatusCode}.");
            }

            using var documentoAssociacoes =
                JsonDocument.Parse(conteudoAssociacoes);

            var raizAssociacoes = documentoAssociacoes.RootElement;

            if (raizAssociacoes.TryGetProperty("results", out var contatos))
            {
                foreach (var contatoAssociado in contatos.EnumerateArray())
                {
                    if (contatoAssociado.TryGetProperty(
                        "toObjectId",
                        out var idAssociado))
                    {
                        contatosAssociados.Add(idAssociado.ToString());
                    }
                }
            }

            after = null;

            if (raizAssociacoes.TryGetProperty("paging", out var paging) &&
                paging.TryGetProperty("next", out var next) &&
                next.TryGetProperty("after", out var afterProperty))
            {
                after = afterProperty.GetString();
            }

        } while (!string.IsNullOrWhiteSpace(after));

        // O negócio precisa conter o contato que originou a oportunidade.
        if (contatosAssociados.Count == 0)
        {
            throw new InvalidOperationException(
                "Integridade comprometida no HubSpot: o negócio não possui contatos associados. Nenhuma associação foi alterada.");
        }

        if (!contatosAssociados.Contains(contactId))
        {
            throw new InvalidOperationException(
                "Conflito de associação no HubSpot: o negócio não está associado ao contato esperado. Nenhuma associação foi alterada.");
        }


        return dealId;
    }

    public async Task<string> CriarNegocioAsync(
        Lead lead,
        string contactId,
        CancellationToken cancellationToken = default)
    {
        GarantirTokenConfigurado();

        if (string.IsNullOrWhiteSpace(contactId))
            throw new InvalidOperationException(
                "Não é possível criar um negócio sem um ID de contato válido.");

        var negocioExistente = await BuscarNegocioPorLeadIdAsync(
            lead.Id,
            contactId,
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
                $"Falha ao criar negócio no HubSpot. HTTP {(int)resposta.StatusCode}.");
        }

        using var documento = JsonDocument.Parse(conteudo);

        return documento.RootElement
            .GetProperty("id")
            .GetString()!;
    }

    private static string? NormalizarFormularioDeOrigem(string? valor) =>
        ChaveEnum(valor) switch
        {
            "home" => "home",
            "imovel" or "pagina_do_imovel" or "pagina_imovel" or "property" =>
                "pagina_do_imovel",
            _ => null
        };

    private static string? NormalizarOrigemDoLead(string? valor) =>
        ChaveEnum(valor) switch
        {
            null => null,
            "google_ads" => "google_ads",
            "meta_ads" => "meta_ads",
            "google_organico" or "busca_organica_google" or "busca_organica" =>
                "busca_organica_google",
            "direto" or "acesso_direto" => "acesso_direto",
            "instagram_organico" => "instagram_organico",
            "indicacao" => "indicação",
            _ => "outros"
        };

    private static string? NormalizarTipoDeInteresse(string? valor) =>
        ChaveEnum(valor) switch
        {
            "comprar" or "comprar_imovel" or "compra" => "Comprar imóvel",
            "vender" or "vender_imovel" or "venda" => "Vender imóvel",
            "agendar_visita" or "visita" => "Agendar visita",
            "solicitar_informacoes" or "solicitar_informacao" or "informacoes" =>
                "Solicitar informações",
            _ => null
        };

    private static string? NormalizarFaixaDeInvestimento(string? valor) =>
        ChaveEnum(valor) switch
        {
            "ate_200_mil" or "ate_r_200_mil" => "ate_200_mil",
            "200_mil_a_300_mil" or "r_200_mil_a_r_300_mil" => "200_mil_a_300_mil",
            "300_mil_ate_500_mil" or "r_300_mil_ate_r_500_mil" => "300_mil_ate_500_mil",
            "500_mil_a_1_milhao" or "r_500_mil_a_r_1_milhao" => "500_mil_a_1_milhao",
            "1_milhao_a_2_milhoes" or "r_1_milhao_a_r_2_milhoes" => "1_milhao_a_2_milhoes",
            "2_milhoes_a_5_milhoes" or "r_2_milhoes_a_r_5_milhoes" => "2_milhoes_a_5_milhoes",
            "acima_5_milhoes" or "acima_de_r_5_milhoes" => "acima_5_milhoes",
            "ainda_nao_definido" => "ainda_nao_definido",
            _ => null
        };

    private static string? ChaveEnum(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            return null;

        var normalizado = valor.Trim()
            .ToLowerInvariant()
            .Normalize(NormalizationForm.FormD);

        var builder = new StringBuilder(normalizado.Length);
        var ultimoSeparador = true;

        foreach (var caractere in normalizado)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(caractere) ==
                UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (char.IsLetterOrDigit(caractere))
            {
                builder.Append(caractere);
                ultimoSeparador = false;
            }
            else if (!ultimoSeparador)
            {
                builder.Append('_');
                ultimoSeparador = true;
            }
        }

        var chave = builder.ToString().Trim('_');
        return chave.Length == 0 ? null : chave;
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
