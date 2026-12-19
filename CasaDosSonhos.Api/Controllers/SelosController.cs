using CasaDosSonhos.Api.Data;
using CasaDosSonhos.Api.DTOs;
using CasaDosSonhos.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CasaDosSonhos.Api.Security;

namespace CasaDosSonhos.Api.Controllers;

[ApiController]
[Route("api/selos")]
public class SelosController : ControllerBase
{
    private readonly AppDbContext _context;
    public SelosController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<List<SeloResponseDto>>> Listar()
    {
        var lista = await _context.Selos.OrderBy(s => s.Nome).ToListAsync();
        return Ok(lista.Select(s => new SeloResponseDto(s.Id, s.Nome)).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SeloResponseDto>> GetPorId(Guid id)
    {
        var s = await _context.Selos.FindAsync(id);
        if (s == null) return NotFound();
        return Ok(new SeloResponseDto(s.Id, s.Nome));
    }

    [HttpPost]
    [ServiceFilter(typeof(AdminApiKeyFilter))]
    public async Task<ActionResult<SeloResponseDto>> Criar(SeloCreateDto dto)
    {
        var selo = new Selo { Id = Guid.NewGuid(), Nome = dto.Nome };
        _context.Selos.Add(selo);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetPorId), new { id = selo.Id }, new SeloResponseDto(selo.Id, selo.Nome));
    }

    [HttpPut("{id:guid}")]
    [ServiceFilter(typeof(AdminApiKeyFilter))]
    public async Task<IActionResult> Atualizar(Guid id, SeloUpdateDto dto)
    {
        var s = await _context.Selos.FindAsync(id);
        if (s == null) return NotFound();
        s.Nome = dto.Nome;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ServiceFilter(typeof(AdminApiKeyFilter))]
    public async Task<IActionResult> Deletar(Guid id)
    {
        var s = await _context.Selos.FindAsync(id);
        if (s == null) return NotFound();
        _context.Selos.Remove(s);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
