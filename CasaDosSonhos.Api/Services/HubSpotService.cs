using System.Globalization;
using System.Net;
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
    private readonly string? _ownerId;
    private readonly string? _portalId;
    private readonly string? _formId;
    private readonly string _siteUrl;
    private readonly ILogger<HubSpotService>? _logger;

    public HubSpotService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<HubSpotService>? logger = null)
    {
        _httpClient = httpClient;

        _accessToken = configuration["HubSpot:AccessToken"]
            ?? configuration["HUBSPOT_ACCESS_TOKEN"];

        _ownerId = configuration["HubSpot:OwnerId"]
            ?? configuration["HUBSPOT_OWNER_ID"];

        _portalId = configuration["HubSpot:PortalId"]
            ?? configuration["HUBSPOT_PORTAL_ID"];

        _formId = configuration["HubSpot:FormId"]
            ?? configuration["HUBSPOT_FORM_ID"];

        _siteUrl = configuration["HubSpot:SiteUrl"]
            ?? configuration["HUBSPOT_SITE_URL"]
            ?? "https://www.casadossonhosluxo.com.br";

        _logger = logger;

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

    private async Task<bool> EnviarFormularioAtribuicaoAsync(
        Lead lead,
        string primeiroNome,
        string emailLead,
        string? ipVisitante,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_portalId) ||
            string.IsNullOrWhiteSpace(_formId))
            return false;

        var hutk = string.IsNullOrWhiteSpace(lead.HubspotUtk)
            ? null
            : lead.HubspotUtk.Trim();

        var pageUri = CanonicalizarPaginaDeOrigem(lead.PaginaDeOrigem);

        if (hutk is null && pageUri is null)
            return false;

        var campos = new List<object>
        {
            new { objectTypeId = "0-1", name = "email", value = emailLead },
            new { objectTypeId = "0-1", name = "firstname", value = primeiroNome }
        };

        if (!string.IsNullOrWhiteSpace(lead.Telefone))
        {
            campos.Add(new
            {
                objectTypeId = "0-1",
                name = "phone",
                value = lead.Telefone.Trim()
            });
        }

        string? ipNormalizado = null;

        if (!string.IsNullOrWhiteSpace(ipVisitante) &&
            IPAddress.TryParse(ipVisitante.Trim(), out var ip))
        {
            ipNormalizado = ip.IsIPv4MappedToIPv6
                ? ip.MapToIPv4().ToString()
                : ip.ToString();
        }

        var pageName = !string.IsNullOrWhiteSpace(lead.ImovelDeInteresse)
            ? lead.ImovelDeInteresse.Trim()
            : "Casa dos Sonhos - Lead do site";

        Dictionary<string, string> CriarContexto(bool incluirHutk)
        {
            var contexto = new Dictionary<string, string>();

            if (incluirHutk && hutk is not null)
                contexto["hutk"] = hutk;

            if (pageUri is not null)
            {
                contexto["pageUri"] = pageUri;
                contexto["pageName"] = pageName;
            }
            else if (!incluirHutk)
            {
                // Hutk invalido e sem pagina de origem: registra a conversao
                // na home oficial em vez de perder a atribuicao inteira.
                contexto["pageUri"] = _siteUrl.TrimEnd('/') + "/";
                contexto["pageName"] = pageName;
            }

            if (ipNormalizado is not null)
                contexto["ipAddress"] = ipNormalizado;

            return contexto;
        }

        async Task<(bool Sucesso, bool HutkInvalido, int? StatusCode)> EnviarAsync(
            Dictionary<string, string> contexto)
        {
            using var resposta = await _httpClient.PostAsJsonAsync(
                $"https://api.hsforms.com/submissions/v3/integration/submit/{_portalId.Trim()}/{_formId.Trim()}",
                new { fields = campos, context = contexto },
                cancellationToken);

            if (resposta.IsSuccessStatusCode)
                return (true, false, (int)resposta.StatusCode);

            var conteudo = await resposta.Content.ReadAsStringAsync(cancellationToken);
            var hutkInvalido = conteudo.Contains(
                "INVALID_HUTK",
                StringComparison.OrdinalIgnoreCase);

            return (false, hutkInvalido, (int)resposta.StatusCode);
        }

        try
        {
            var primeira = await EnviarAsync(CriarContexto(incluirHutk: true));

            if (primeira.Sucesso)
                return true;

            _logger?.LogWarning(
                "Formulario de atribuicao recusado. HTTP {StatusCode}. HutkInvalido={HutkInvalido}. HutkPresente={HutkPresente}. PageUriPresente={PageUriPresente}.",
                primeira.StatusCode,
                primeira.HutkInvalido,
                hutk is not null,
                pageUri is not null);

            if (!primeira.HutkInvalido || hutk is null)
                return false;

            var segunda = await EnviarAsync(CriarContexto(incluirHutk: false));

            if (!segunda.Sucesso)
            {
                _logger?.LogWarning(
                    "Formulario de atribuicao sem hutk tambem recusado. HTTP {StatusCode}.",
                    segunda.StatusCode);
            }

            return segunda.Sucesso;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            // Atribuicao nao pode impedir a sincronizacao do lead.
            _logger?.LogWarning(
                "Falha ao enviar formulario de atribuicao. Tipo={TipoErro}.",
                ex.GetType().Name);
            return false;
        }
    }

    private string? CanonicalizarPaginaDeOrigem(string? paginaDeOrigem)
    {
        if (string.IsNullOrWhiteSpace(paginaDeOrigem))
            return null;

        if (!Uri.TryCreate(paginaDeOrigem.Trim(), UriKind.Absolute, out var pagina) ||
            (pagina.Scheme != Uri.UriSchemeHttp &&
             pagina.Scheme != Uri.UriSchemeHttps))
            return null;

        if (!Uri.TryCreate(_siteUrl, UriKind.Absolute, out var site))
            return pagina.ToString();

        // O formulario so registra conversao e fonte em dominio rastreado.
        // Troca scheme e host pelo dominio oficial preservando caminho e UTM.
        var builder = new UriBuilder(site)
        {
            Path = pagina.AbsolutePath,
            Query = pagina.Query.TrimStart('?'),
            Fragment = string.Empty
        };

        return builder.Uri.ToString();
    }

    public async Task<string> SincronizarContatoAsync(
        Lead lead,
        string? ipVisitante = null,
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

        // Formulario primeiro: registra conversao e atribuicao antes do CRM.
        var formularioEnviado = await EnviarFormularioAtribuicaoAsync(
            lead,
            partesNome[0],
            emailLead,
            ipVisitante,
            cancellationToken);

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
        AdicionarSePreenchido(propriedades, "hubspot_owner_id", lead.Corretor?.HubspotOwnerId ?? _ownerId);

        string? contatoExistenteId = null;
        string? leadStatusAtual = null;
        var tentativasBusca = formularioEnviado ? 6 : 1;

        for (var tentativa = 1; tentativa <= tentativasBusca; tentativa++)
        {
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
                properties = new[] { "email", "hs_lead_status" },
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
                    "A busca de contatos retornou mais de uma pagina. Sincronizacao interrompida para evitar resultados incompletos.");
            }

            if (resultados.GetArrayLength() > 1)
            {
                throw new InvalidOperationException(
                    "Busca ambigua no HubSpot: mais de um contato encontrado. Sincronizacao interrompida.");
            }

            if (resultados.GetArrayLength() == 1)
            {
                var contato = resultados[0];

                contatoExistenteId = contato.GetProperty("id").GetString()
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
                        "Conflito de identidade no HubSpot. O e-mail pesquisado nao corresponde ao e-mail principal do contato. Nenhuma alteracao foi realizada.");
                }

                leadStatusAtual = contato
                    .GetProperty("properties")
                    .TryGetProperty("hs_lead_status", out var leadStatusProperty)
                        ? leadStatusProperty.GetString()
                        : null;

                break;
            }

            if (tentativa < tentativasBusca)
                await Task.Delay(1500, cancellationToken);
        }

        HttpResponseMessage resposta;

        if (contatoExistenteId is not null)
        {
            if (string.IsNullOrWhiteSpace(leadStatusAtual))
                propriedades["hs_lead_status"] = "NEW";

            resposta = await _httpClient.PatchAsJsonAsync(
                $"/crm/v3/objects/contacts/{contatoExistenteId}",
                new { properties = propriedades },
                cancellationToken);
        }
        else
        {
            // Nenhum contato encontrado: criar um novo.
            var propriedadesNovoContato = new Dictionary<string, string>(propriedades)
            {
                ["email"] = emailLead,
            ["hs_lead_status"] = "NEW"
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
            ["dealtype"] = "newbusiness",
            ["id_do_lead_casa_dos_sonhos"] = lead.Id.ToString()
        };

        AdicionarSePreenchido(propriedades, "hubspot_owner_id", lead.Corretor?.HubspotOwnerId ?? _ownerId);

        var dataPrevistaFechamento = new DateTimeOffset(
                DateTime.SpecifyKind(lead.CreatedAt.Date.AddDays(90), DateTimeKind.Utc))
            .ToUnixTimeMilliseconds()
            .ToString(CultureInfo.InvariantCulture);
        propriedades["closedate"] = dataPrevistaFechamento;
        propriedades["expected_closing_date"] = dataPrevistaFechamento;

        AdicionarSePreenchido(
            propriedades,
            "deal_source",
            NormalizarOrigemDoNegocio(lead.OrigemDoLead));
        AdicionarSePreenchido(
            propriedades,
            "negotiated_property_type",
            NormalizarTipoImovelNegociado(lead.Imovel?.TipoImovel));

        if (lead.Imovel?.Preco is > 0)
        {
            var preco = lead.Imovel.Preco.Value
                .ToString("0.00", CultureInfo.InvariantCulture);
            propriedades["amount"] = preco;
            propriedades["asking_price"] = preco;
        }

        AdicionarSePreenchido(
            propriedades,
            "description",
            MontarDescricaoNegocio(lead));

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

    private static string? NormalizarOrigemDoNegocio(string? valor) =>
        NormalizarOrigemDoLead(valor) switch
        {
            "google_ads" or "meta_ads" => "online_ads",
            "instagram_organico" => "social_media",
            "indica\u00E7\u00E3o" => "referral",
            "busca_organica_google" or "acesso_direto" or "outros" => "website",
            _ => null
        };

    private static string? NormalizarTipoImovelNegociado(string? valor)
    {
        var chave = ChaveEnum(valor);
        if (chave is null)
            return null;
        if (chave.Contains("apartamento"))
            return "apartment";
        if (chave.Contains("terreno") || chave.Contains("lote"))
            return "land";
        if (chave.Contains("comercial") || chave.Contains("sala") || chave.Contains("loja"))
            return "office";
        if (chave.Contains("casa"))
            return "house";
        return null;
    }

    private static string? MontarDescricaoNegocio(Lead lead)
    {
        var linhas = new List<string>();

        void Adicionar(string rotulo, string? valor)
        {
            if (!string.IsNullOrWhiteSpace(valor))
                linhas.Add($"{rotulo}: {valor.Trim()}");
        }

        Adicionar(
            "Tipo de interesse",
            NormalizarTipoDeInteresse(lead.TipoDeInteresse) ?? lead.TipoDeInteresse);
        Adicionar("Im\u00F3vel", lead.Imovel?.Nome ?? lead.ImovelDeInteresse);
        Adicionar("C\u00F3digo do im\u00F3vel", lead.Imovel?.Codigo);
        Adicionar(
            "Cidade/Bairro",
            lead.Imovel is null
                ? null
                : string.Join(
                    " - ",
                    new[] { $"{lead.Imovel.Cidade}/{lead.Imovel.Uf}", lead.Imovel.Bairro }
                        .Where(v => !string.IsNullOrWhiteSpace(v))));
        Adicionar("Corretor respons\u00E1vel", lead.Corretor?.Nome);
        Adicionar("CRECI", lead.Corretor?.Creci);
        Adicionar(
            "Formul\u00E1rio de origem",
            NormalizarFormularioDeOrigem(lead.FormularioDeOrigem));
        Adicionar("Origem do lead", NormalizarOrigemDoLead(lead.OrigemDoLead));
        Adicionar("Canal", lead.Canal);
        Adicionar(
            "Faixa de investimento",
            NormalizarFaixaDeInvestimento(lead.FaixaDeInvestimento)?.Replace('_', ' '));
        Adicionar("UTM source", lead.UtmSource);
        Adicionar("UTM medium", lead.UtmMedium);
        Adicionar("UTM campaign", lead.UtmCampaign);
        Adicionar("UTM term", lead.UtmTerm);
        Adicionar("UTM content", lead.UtmContent);
        Adicionar(
            "P\u00E1gina do im\u00F3vel",
            string.IsNullOrWhiteSpace(lead.Imovel?.Slug)
                ? null
                : $"https://www.casadossonhosluxo.com.br/imovel/{lead.Imovel!.Slug}");
        Adicionar("Experimento", lead.ExperimentoId?.ToString());
        Adicionar("Variante", lead.Variante);
        Adicionar("Pagina de origem", lead.PaginaDeOrigem);
        Adicionar("Referrer", lead.Referrer);
        Adicionar(
            "Cidade do visitante",
            string.Join(
                " - ",
                new[] { lead.UserCity, lead.UserRegion, lead.UserCountry }
                    .Where(v => !string.IsNullOrWhiteSpace(v))));
        Adicionar("VisitorId", lead.VisitorId);
        Adicionar("Mensagem", lead.Mensagem);

        return linhas.Count == 0 ? null : string.Join("\n", linhas);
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
