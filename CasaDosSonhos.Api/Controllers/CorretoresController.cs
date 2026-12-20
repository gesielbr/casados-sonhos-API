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
        return Ok(lista.Select(c => new CorretorResponseDto(c.Id, c.Nome, c.Cargo, c.FotoUrl, c.Creci, c.Telefone)).ToList());
    }

    [HttpGet("{id:guid}")]
    [ServiceFilter(typeof(AdminApiKeyFilter))]
    public async Task<ActionResult<CorretorResponseDto>> GetPorId(Guid id)
    {
        var c = await _context.Corretores.FindAsync(id);
        if (c == null) return NotFound();
        return Ok(new CorretorResponseDto(c.Id, c.Nome, c.Cargo, c.FotoUrl, c.Creci, c.Telefone));
    }

    [HttpPost]
    [ServiceFilter(typeof(AdminApiKeyFilter))]
    public async Task<ActionResult<CorretorResponseDto>> Criar(CorretorCreateDto dto)
    {
        var corretor = new Corretor { Id = Guid.NewGuid(), Nome = dto.Nome, Cargo = dto.Cargo, FotoUrl = dto.FotoUrl, Creci = dto.Creci, Telefone = dto.Telefone };
        _context.Corretores.Add(corretor);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetPorId), new { id = corretor.Id }, new CorretorResponseDto(corretor.Id, corretor.Nome, corretor.Cargo, corretor.FotoUrl, corretor.Creci, corretor.Telefone));
    }

    [HttpPut("{id:guid}")]
    [ServiceFilter(typeof(AdminApiKeyFilter))]
    public async Task<IActionResult> Atualizar(Guid id, CorretorUpdateDto dto)
    {
        var c = await _context.Corretores.FindAsync(id);
        if (c == null) return NotFound();
        c.Nome = dto.Nome; c.Cargo = dto.Cargo; c.FotoUrl = dto.FotoUrl; c.Creci = dto.Creci; c.Telefone = dto.Telefone;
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
}
