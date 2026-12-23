using System.Net;
using System.Text.Json;
using CasaDosSonhos.Api.Data;
using CasaDosSonhos.Api.DTOs;
using CasaDosSonhos.Api.Models;
using CasaDosSonhos.Api.Security;
using CasaDosSonhos.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace CasaDosSonhos.Api.Controllers;

[ApiController]
[Route("api/leads")]
public class LeadsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly HubSpotService _hubSpotService;
    private readonly LeadAttributionService _leadAttributionService;
    private readonly ILogger<LeadsController> _logger;

    public LeadsController(
        AppDbContext context,
        HubSpotService hubSpotService,
        LeadAttributionService leadAttributionService,
        ILogger<LeadsController> logger)
    {
        _context = context;
        _hubSpotService = hubSpotService;
        _leadAttributionService = leadAttributionService;
        _logger = logger;
    }

    [HttpGet]
    [ServiceFilter(typeof(AdminApiKeyFilter))]
    public async Task<ActionResult<List<LeadResponseDto>>> Listar()
    {
        try
        {
            var lista = await _context.Leads
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();

            return Ok(lista.Select(ToResponseDto).ToList());
        }
        catch (Exception ex)
        {
                        _logger.LogError("Falha ao listar leads. Tipo de erro: {TipoErro}", ex.GetType().Name);
            return StatusCode(500, new { erro = "Não foi possível consultar os leads." });
        }
    }

    [HttpGet("{id:guid}")]
    [ServiceFilter(typeof(AdminApiKeyFilter))]
    public async Task<ActionResult<LeadResponseDto>> GetPorId(Guid id)
    {
        var l = await _context.Leads.FindAsync(id);

        if (l == null)
            return NotFound();

        return Ok(ToResponseDto(l));
    }

    [HttpDelete("{id:guid}")]
    [ServiceFilter(typeof(AdminApiKeyFilter))]
    public async Task<IActionResult> Deletar(Guid id, CancellationToken cancellationToken)
    {
        var lead = await _context.Leads.FindAsync([id], cancellationToken);
        if (lead == null) return NotFound();

        var negocios = await _context.Negocios
            .Where(n => n.LeadId == id)
            .ToListAsync(cancellationToken);
        _context.Negocios.RemoveRange(negocios);
        _context.Leads.Remove(lead);
        await _context.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpPost]
    [EnableRateLimiting("leads")]
    public async Task<ActionResult<LeadResponseDto>> Criar(
        LeadCreateDto dto,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(dto.Website))
        {
            return BadRequest(new { erro = "Não foi possível enviar sua mensagem." });
        }

        LeadAttributionResult atribuicao;

        try
        {
            atribuicao = await _leadAttributionService.ResolverAsync(
                dto.ImovelId,
                dto.ImovelSlug,
                dto.FormularioDeOrigem,
                cancellationToken);
        }
        catch (LeadAttributionException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }

        var limiteDedupe = DateTime.UtcNow.AddMinutes(-5);
        var emailNormalizado = dto.Email.Trim().ToLowerInvariant();
        var telefoneDigitos = SomenteDigitos(dto.Telefone);

        var recentes = await _context.Leads
            .Where(l => l.CreatedAt >= limiteDedupe && l.ImovelId == atribuicao.ImovelId)
            .OrderByDescending(l => l.CreatedAt)
            .Take(50)
            .ToListAsync(cancellationToken);

        var duplicado = recentes.FirstOrDefault(l =>
            string.Equals(l.Email?.Trim(), emailNormalizado, StringComparison.OrdinalIgnoreCase) ||
            SomenteDigitos(l.Telefone) == telefoneDigitos);

        if (duplicado != null)
        {
            return CreatedAtAction(
                nameof(GetPorId),
                new { id = duplicado.Id },
                ToResponseDto(duplicado));
        }

        var lead = new Lead
        {
            Id = Guid.NewGuid(),
            ImovelId = atribuicao.ImovelId,
            CorretorId = atribuicao.CorretorId,
            Nome = dto.Nome,
            Telefone = dto.Telefone,
            Email = dto.Email,
            Mensagem = dto.Mensagem,
            Canal = dto.Canal,
            UtmSource = dto.UtmSource,
            UtmMedium = dto.UtmMedium,
            UtmCampaign = dto.UtmCampaign,
            UtmTerm = dto.UtmTerm,
            UtmContent = dto.UtmContent,
            Gclid = dto.Gclid,
            Fbclid = dto.Fbclid,
            Fbp = dto.Fbp,
            Fbc = dto.Fbc,
            Gbraid = dto.Gbraid,
            Wbraid = dto.Wbraid,
            GaClientId = dto.GaClientId,
            GaSessionId = dto.GaSessionId,
            HubspotUtk = dto.HubspotUtk,
            ExperimentoId = dto.ExperimentoId,
            Variante = dto.Variante,
            TipoDeInteresse = dto.TipoDeInteresse,
            ImovelDeInteresse = dto.ImovelDeInteresse,
            FormularioDeOrigem = dto.FormularioDeOrigem,
            OrigemDoLead = dto.OrigemDoLead,
            FaixaDeInvestimento = dto.FaixaDeInvestimento,
            PaginaDeOrigem = dto.PaginaDeOrigem,
            Referrer = dto.Referrer,
            VisitorId = dto.VisitorId,
            UserCity = dto.UserCity,
            UserRegion = dto.UserRegion,
            UserCountry = dto.UserCountry,
            HubspotSyncStatus = "Pendente",
            Status = "Novo",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        lead.Imovel = atribuicao.Imovel;
        lead.Corretor = atribuicao.Corretor;

        // 1. Salva o lead no Neon antes de chamar o HubSpot.
        _context.Leads.Add(lead);
        await _context.SaveChangesAsync(cancellationToken);

        var negocio = await CriarNegocioLocalAsync(lead, cancellationToken);

        // 2. Sincroniza o contato no HubSpot.
        string contactId;

        try
        {
            contactId = await _hubSpotService.SincronizarContatoAsync(
                lead,
                ObterIpVisitante(),
                cancellationToken);
        }
        catch (Exception ex)
        {
            lead.HubspotSyncStatus = "Falha";
            lead.HubspotUltimoErro = DescreverFalha(ex);
            lead.UpdatedAt = DateTime.UtcNow;
            negocio.StatusSincronizacao = "Falha";
            negocio.UltimoErroSincronizacao = lead.HubspotUltimoErro;
            negocio.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            await RegistrarLogAsync(
                lead.Id,
                "SincronizarContato",
                "Falha",
                DescreverFalha(ex),
                ObterHttpStatusCode(ex));

            return CreatedAtAction(
                nameof(GetPorId),
                new { id = lead.Id },
                ToResponseDto(lead));
        }

        // Guarda o ID do contato no Neon.
        lead.HubspotContactId = contactId;
        lead.HubspotSyncStatus = "Parcial";
        lead.HubspotUltimoErro = null;
        lead.UpdatedAt = DateTime.UtcNow;
        negocio.HubspotContactId = contactId;
        negocio.StatusSincronizacao = "Parcial";
        negocio.UltimoErroSincronizacao = null;
        negocio.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        await RegistrarLogAsync(
            lead.Id,
            "SincronizarContato",
            "Sucesso",
            contactId);

        // 3. Cria o negócio associado ao contato.
        try
        {
            var dealId = await _hubSpotService.CriarNegocioAsync(
                lead,
                contactId,
                cancellationToken);
            lead.HubspotDealId = dealId;
            lead.HubspotSyncStatus = "Sincronizado";
            lead.HubspotSincronizadoEm = DateTime.UtcNow;
            lead.HubspotUltimoErro = null;
            lead.UpdatedAt = DateTime.UtcNow;
            negocio.HubspotDealId = dealId;
            negocio.HubspotContactId = contactId;
            negocio.StatusSincronizacao = "Sincronizado";
            negocio.SincronizadoEm = lead.HubspotSincronizadoEm;
            negocio.UltimoErroSincronizacao = null;
            negocio.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            await RegistrarLogAsync(
                lead.Id,
                "CriarNegocio",
                "Sucesso",
                dealId);
        }
        catch (Exception ex)
        {
            lead.HubspotSyncStatus = "Parcial";
            lead.HubspotUltimoErro = DescreverFalha(ex);
            lead.UpdatedAt = DateTime.UtcNow;
            negocio.StatusSincronizacao = "Parcial";
            negocio.UltimoErroSincronizacao = lead.HubspotUltimoErro;
            negocio.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            await RegistrarLogAsync(
                lead.Id,
                "CriarNegocio",
                "Falha",
                DescreverFalha(ex),
                ObterHttpStatusCode(ex));
        }

        return CreatedAtAction(
            nameof(GetPorId),
            new { id = lead.Id },
            ToResponseDto(lead));
    }

    private async Task<Negocio> CriarNegocioLocalAsync(
        Lead lead,
        CancellationToken cancellationToken)
    {
        var estagio = await _context.EstagiosFunil
            .FirstOrDefaultAsync(
                e => e.HubspotStageId == "1504084044" && e.Ativo,
                cancellationToken);

        var valor = lead.Imovel?.Preco;
        var probabilidade = estagio?.Probabilidade ?? 0.10m;
        var agora = DateTime.UtcNow;

        var negocio = new Negocio
        {
            Id = Guid.NewGuid(),
            LeadId = lead.Id,
            ImovelId = lead.ImovelId,
            CorretorId = lead.CorretorId,
            EstagioFunilId = estagio?.Id,
            Nome = MontarNomeNegocio(lead),
            HubspotPipelineId = estagio?.HubspotPipelineId ?? "default",
            HubspotStageId = estagio?.HubspotStageId ?? "1504084044",
            Valor = valor,
            ValorSolicitado = valor,
            Probabilidade = probabilidade,
            ValorPonderado = valor.HasValue ? valor.Value * probabilidade : null,
            Origem = lead.OrigemDoLead,
            TipoNegocio = "newbusiness",
            TipoImovelNegociado = lead.Imovel?.TipoImovel,
            Descricao = lead.Mensagem,
            DataPrevistaFechamento = DateTime.SpecifyKind(
                lead.CreatedAt.Date.AddDays(90),
                DateTimeKind.Utc),
            StatusSincronizacao = "Pendente",
            CreatedAt = agora,
            UpdatedAt = agora
        };

        _context.Negocios.Add(negocio);
        await _context.SaveChangesAsync(cancellationToken);
        return negocio;
    }

    private static string MontarNomeNegocio(Lead lead)
    {
        var nome = lead.Imovel is null
            ? $"{lead.Nome} - Lead home"
            : $"{lead.Nome} - {lead.Imovel.Nome}";

        return nome.Length <= 200 ? nome : nome[..200];
    }

    private static int? ObterHttpStatusCode(Exception ex)
    {
        return ex is HttpRequestException { StatusCode: not null } httpException
            ? (int)httpException.StatusCode.Value
            : null;
    }

    private static string SomenteDigitos(string? valor)
    {
        var digitos = new string((valor ?? string.Empty).Where(char.IsDigit).ToArray());
        return digitos.StartsWith("00") ? digitos[2..] : digitos;
    }

    private async Task RegistrarLogAsync(
        Guid leadId,
        string tipoEvento,
        string status,
        string resposta,
        int? httpStatusCode = null)
    {
        var log = new WebhookLog
        {
            Id = Guid.NewGuid(),
            Destino = "HubSpot",
            TipoEvento = tipoEvento,
            LeadId = leadId,
            Payload = JsonSerializer.Serialize(new { leadId }),
            Status = status,
            Tentativas = 1,
            Resposta = resposta,
            HttpStatusCode = httpStatusCode,
            UltimaTentativaEm = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.WebhookLogs.Add(log);

        await _context.SaveChangesAsync();
    }

    private static string DescreverFalha(Exception ex)
    {
        if (ex is HttpRequestException httpException &&
            httpException.StatusCode.HasValue)
        {
            return $"Falha na integração com HubSpot. HTTP {(int)httpException.StatusCode.Value}.";
        }

        return $"Falha na integração com HubSpot. Tipo: {ex.GetType().Name}.";
    }
    private static LeadResponseDto ToResponseDto(Lead l)
    {
        return new LeadResponseDto(
            l.Id,
            l.ImovelId,
            l.CorretorId,
            l.Nome,
            l.Telefone,
            l.Email,
            l.Mensagem,
            l.Canal,
            l.UtmSource,
            l.UtmMedium,
            l.UtmCampaign,
            l.UtmTerm,
            l.UtmContent,
            l.Gclid,
            l.Fbclid,
            l.Fbp,
            l.Fbc,
            l.Gbraid,
            l.Wbraid,
            l.GaClientId,
            l.GaSessionId,
            l.HubspotUtk,
            l.ExperimentoId,
            l.Variante,
            l.Status,
            l.CreatedAt,
            l.TipoDeInteresse,
            l.ImovelDeInteresse,
            l.FormularioDeOrigem,
            l.OrigemDoLead,
            l.FaixaDeInvestimento,
            l.HubspotContactId,
            l.HubspotDealId,
            l.PaginaDeOrigem,
            l.Referrer,
            l.VisitorId,
            l.UserCity,
            l.UserRegion,
            l.UserCountry,
            l.HubspotSyncStatus,
            l.HubspotSincronizadoEm,
            l.HubspotUltimoErro,
            l.UpdatedAt);
    }

    private string? ObterIpVisitante()
    {
        var httpContext = ControllerContext?.HttpContext;

        if (httpContext is null)
            return null;

        var candidatos = new List<string?>();

        var forwardedFor = httpContext.Request.Headers["X-Forwarded-For"].ToString();

        if (!string.IsNullOrWhiteSpace(forwardedFor))
            candidatos.Add(forwardedFor.Split(',')[0]);

        candidatos.Add(httpContext.Request.Headers["X-Real-IP"].ToString());
        candidatos.Add(httpContext.Connection.RemoteIpAddress?.ToString());

        foreach (var candidato in candidatos)
        {
            if (!string.IsNullOrWhiteSpace(candidato) &&
                IPAddress.TryParse(candidato.Trim(), out var ip))
            {
                return ip.IsIPv4MappedToIPv6
                    ? ip.MapToIPv4().ToString()
                    : ip.ToString();
            }
        }

        return null;
    }
}

