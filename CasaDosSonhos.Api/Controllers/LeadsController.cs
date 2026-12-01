using CasaDosSonhos.Api.Data;
using CasaDosSonhos.Api.DTOs;
using CasaDosSonhos.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CasaDosSonhos.Api.Controllers;

[ApiController]
[Route("api/leads")]
public class LeadsController : ControllerBase
{
    private readonly AppDbContext _context;
    public LeadsController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<List<LeadResponseDto>>> Listar()
    {
        var lista = await _context.Leads.OrderByDescending(l => l.CreatedAt).ToListAsync();
        return Ok(lista.Select(ToResponseDto).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LeadResponseDto>> GetPorId(Guid id)
    {
        var l = await _context.Leads.FindAsync(id);
        if (l == null) return NotFound();
        return Ok(ToResponseDto(l));
    }

    [HttpPost]
    public async Task<ActionResult<LeadResponseDto>> Criar(LeadCreateDto dto)
    {
        var lead = new Lead
        {
            Id = Guid.NewGuid(),
            ImovelId = dto.ImovelId,
            CorretorId = dto.CorretorId,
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
            OrigemDoLead = dto.OrigemDoLead,
            FaixaDeInvestimento = dto.FaixaDeInvestimento,
            Status = "Novo",
            CreatedAt = DateTime.UtcNow
        };
        _context.Leads.Add(lead);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetPorId), new { id = lead.Id }, ToResponseDto(lead));
    }

    private static LeadResponseDto ToResponseDto(Lead l)
    {
        return new LeadResponseDto(l.Id, l.ImovelId, l.CorretorId, l.Nome, l.Telefone, l.Email, l.Mensagem, l.Canal, l.UtmSource, l.UtmMedium, l.UtmCampaign, l.UtmTerm, l.UtmContent, l.Gclid, l.Fbclid, l.Fbp, l.Fbc, l.Gbraid, l.Wbraid, l.GaClientId, l.GaSessionId, l.HubspotUtk, l.ExperimentoId, l.Variante, l.Status, l.CreatedAt, l.TipoDeInteresse,
l.ImovelDeInteresse,
l.OrigemDoLead,
l.FaixaDeInvestimento);
    }
}
