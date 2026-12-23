using CasaDosSonhos.Api.Data;
using CasaDosSonhos.Api.DTOs;
using CasaDosSonhos.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CasaDosSonhos.Api.Security;

namespace CasaDosSonhos.Api.Controllers;

[ApiController]
[Route("api/corretores")]
public class CorretoresController : ControllerBase
{
    private readonly AppDbContext _context;
    public CorretoresController(AppDbContext context) => _context = context;

    [HttpGet]
    [ServiceFilter(typeof(AdminApiKeyFilter))]
    public async Task<ActionResult<List<CorretorResponseDto>>> Listar()
    {
        var lista = await _context.Corretores.OrderBy(c => c.Nome).ToListAsync();
        return Ok(lista.Select(ToResponseDto).ToList());
    }

    [HttpGet("{id:guid}")]
    [ServiceFilter(typeof(AdminApiKeyFilter))]
    public async Task<ActionResult<CorretorResponseDto>> GetPorId(Guid id)
    {
        var c = await _context.Corretores.FindAsync(id);
        if (c == null) return NotFound();
        return Ok(ToResponseDto(c));
    }

    [HttpPost]
    [ServiceFilter(typeof(AdminApiKeyFilter))]
    public async Task<ActionResult<CorretorResponseDto>> Criar(CorretorCreateDto dto)
    {
        var agora = DateTime.UtcNow;
        var corretor = new Corretor
        {
            Id = Guid.NewGuid(),
            Nome = dto.Nome.Trim(),
            Cargo = NormalizarTexto(dto.Cargo),
            FotoUrl = NormalizarTexto(dto.FotoUrl),
            Creci = dto.Creci.Trim(),
            Telefone = dto.Telefone.Trim(),
            Email = NormalizarEmail(dto.Email),
            HubspotOwnerId = NormalizarTexto(dto.HubspotOwnerId),
            Ativo = dto.Ativo,
            CreatedAt = agora,
            UpdatedAt = agora
        };
        _context.Corretores.Add(corretor);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetPorId), new { id = corretor.Id }, ToResponseDto(corretor));
    }

    [HttpPut("{id:guid}")]
    [ServiceFilter(typeof(AdminApiKeyFilter))]
    public async Task<IActionResult> Atualizar(Guid id, CorretorUpdateDto dto)
    {
        var c = await _context.Corretores.FindAsync(id);
        if (c == null) return NotFound();
        c.Nome = dto.Nome.Trim();
        c.Cargo = NormalizarTexto(dto.Cargo);
        c.FotoUrl = NormalizarTexto(dto.FotoUrl);
        c.Creci = dto.Creci.Trim();
        c.Telefone = dto.Telefone.Trim();
        c.Email = NormalizarEmail(dto.Email);
        c.HubspotOwnerId = NormalizarTexto(dto.HubspotOwnerId);
        if (dto.Ativo.HasValue) c.Ativo = dto.Ativo.Value;
        c.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ServiceFilter(typeof(AdminApiKeyFilter))]
    public async Task<IActionResult> Deletar(Guid id)
    {
        var c = await _context.Corretores.FindAsync(id);
        if (c == null) return NotFound();
        _context.Corretores.Remove(c);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private static CorretorResponseDto ToResponseDto(Corretor c) => new(
        c.Id,
        c.Nome,
        c.Cargo,
        c.FotoUrl,
        c.Creci,
        c.Telefone,
        c.Email,
        c.HubspotOwnerId,
        c.Ativo,
        c.CreatedAt,
        c.UpdatedAt);

    private static string? NormalizarTexto(string? valor)
    {
        var texto = valor?.Trim();
        return string.IsNullOrWhiteSpace(texto) ? null : texto;
    }

    private static string? NormalizarEmail(string? valor)
    {
        var texto = NormalizarTexto(valor);
        return texto?.ToLowerInvariant();
    }
}
