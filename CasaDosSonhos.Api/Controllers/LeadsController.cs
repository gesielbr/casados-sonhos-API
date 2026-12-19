using System.Text.Json;
using CasaDosSonhos.Api.Data;
using CasaDosSonhos.Api.DTOs;
using CasaDosSonhos.Api.Models;
using CasaDosSonhos.Api.Security;
using CasaDosSonhos.Api.Services;
using Microsoft.AspNetCore.Mvc;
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

    [HttpPost]
    public async Task<ActionResult<LeadResponseDto>> Criar(
        LeadCreateDto dto,
        CancellationToken cancellationToken)
    {
        LeadAttributionResult atribuicao;

        try
        {
            atribuicao = await _leadAttributionService.ResolverAsync(
                dto.ImovelId,
                dto.ImovelSlug,
                cancellationToken);
        }
        catch (LeadAttributionException ex)
        {
            return BadRequest(new { erro = ex.Message });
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
            Status = "Novo",
            CreatedAt = DateTime.UtcNow
        };

        // 1. Salva o lead no Neon antes de chamar o HubSpot.
        _context.Leads.Add(lead);
        await _context.SaveChangesAsync(cancellationToken);

        // 2. Sincroniza o contato no HubSpot.
        string contactId;

        try
        {
            contactId = await _hubSpotService.SincronizarContatoAsync(
                lead,
                cancellationToken);
        }
        catch (Exception ex)
        {
            await RegistrarLogAsync(
                lead.Id,
                "SincronizarContato",
                "Falha",
                DescreverFalha(ex));

            return CreatedAtAction(
                nameof(GetPorId),
                new { id = lead.Id },
                ToResponseDto(lead));
        }

        // Guarda o ID do contato no Neon.
        lead.HubspotContactId = contactId;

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

            await _context.SaveChangesAsync(cancellationToken);

            await RegistrarLogAsync(
                lead.Id,
                "CriarNegocio",
                "Sucesso",
                dealId);
        }
        catch (Exception ex)
        {
            await RegistrarLogAsync(
                lead.Id,
                "CriarNegocio",
                "Falha",
                DescreverFalha(ex));
        }

        return CreatedAtAction(
            nameof(GetPorId),
            new { id = lead.Id },
            ToResponseDto(lead));
    }

    private async Task RegistrarLogAsync(
        Guid leadId,
        string tipoEvento,
        string status,
        string resposta)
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
            CreatedAt = DateTime.UtcNow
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
            l.FaixaDeInvestimento);
    }
}

