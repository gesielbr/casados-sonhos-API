using Microsoft.AspNetCore.Mvc;
using CasaDosSonhos.Api.Data;
using CasaDosSonhos.Api.Dtos;
using CasaDosSonhos.Api.Models;

namespace CasaDosSonhos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CorretoresController : ControllerBase
{
    private readonly AppDbContext _context;

    public CorretoresController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Corretor>> GetAll()
    {
        return Ok(_context.Corretores.ToList());
    }

    [HttpGet("{id:guid}")]
    public ActionResult<Corretor> GetById(Guid id)
    {
        var corretor = _context.Corretores.Find(id);
        if (corretor == null) return NotFound();
        return Ok(corretor);
    }

    [HttpPost]
    public ActionResult<Corretor> Create(CorretorCreateDto dto)
    {
        var corretor = new Corretor
        {
            Nome = dto.Nome,
            Creci = dto.Creci,
            Telefone = dto.Telefone,
            Cargo = dto.Cargo,
            FotoUrl = dto.FotoUrl
        };
        _context.Corretores.Add(corretor);
        _context.SaveChanges();
        return CreatedAtAction(nameof(GetById), new { id = corretor.Id }, corretor);
    }
}
