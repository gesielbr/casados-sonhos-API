using CasaDosSonhos.Api.Data;
using CasaDosSonhos.Api.DTOs;
using CasaDosSonhos.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;
using CasaDosSonhos.Api.Security;

namespace CasaDosSonhos.Api.Controllers;

[ApiController]
[Route("api/imoveis")]
public class ImoveisController : ControllerBase
{
    private readonly AppDbContext _context;
    public ImoveisController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<PagedResultDto<ImovelCardDto>>> GetImoveis([FromQuery] ImovelFiltroDto filtro)
    {
        var query = _context.Imoveis.Include(i => i.Selo).Include(i => i.Corretor).Include(i => i.Imagens).AsQueryable();
        if (!string.IsNullOrWhiteSpace(filtro.Busca))
        {
            var busca = filtro.Busca.ToLower();
            query = query.Where(i => i.Nome.ToLower().Contains(busca) || i.Bairro.ToLower().Contains(busca) || i.Cidade.ToLower().Contains(busca));
        }
        if (!string.IsNullOrWhiteSpace(filtro.Cidade)) query = query.Where(i => i.Cidade == filtro.Cidade);
        if (!string.IsNullOrWhiteSpace(filtro.Bairro)) query = query.Where(i => i.Bairro == filtro.Bairro);
        if (filtro.SeloId.HasValue) query = query.Where(i => i.SeloId == filtro.SeloId.Value);
        if (filtro.PrecoMin.HasValue) query = query.Where(i => i.Preco >= filtro.PrecoMin.Value);
        if (filtro.PrecoMax.HasValue) query = query.Where(i => i.Preco <= filtro.PrecoMax.Value);
        if (filtro.SuitesMin.HasValue) query = query.Where(i => i.Suites >= filtro.SuitesMin.Value);
        if (filtro.Ativo.HasValue) query = query.Where(i => i.Ativo == filtro.Ativo.Value);

        var totalItens = await query.CountAsync();
        var pagina = Math.Max(1, filtro.Pagina);
        var tamanho = Math.Clamp(filtro.TamanhoPagina, 1, 50);
        var totalPaginas = (int)Math.Ceiling(totalItens / (double)tamanho);
        var imoveis = await query.OrderBy(i => i.OrdemHome == null).ThenBy(i => i.OrdemHome).ThenByDescending(i => i.CreatedAt).Skip((pagina - 1) * tamanho).Take(tamanho).ToListAsync();
        var cards = imoveis.Select(ToCardDto).ToList();
        return Ok(new PagedResultDto<ImovelCardDto>(cards, pagina, tamanho, totalItens, totalPaginas));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ImovelResponseDto>> GetPorId(Guid id)
    {
        var imovel = await _context.Imoveis.Include(i => i.Selo).Include(i => i.Corretor).Include(i => i.Imagens).FirstOrDefaultAsync(i => i.Id == id);
        if (imovel == null) return NotFound();
        return Ok(ToResponseDto(imovel));
    }

    [HttpGet("slug/{slug}")]
    public async Task<ActionResult<ImovelResponseDto>> GetPorSlug(string slug)
    {
        var imovel = await _context.Imoveis.Include(i => i.Selo).Include(i => i.Corretor).Include(i => i.Imagens).FirstOrDefaultAsync(i => i.Slug == slug);
        if (imovel == null) return NotFound();
        return Ok(ToResponseDto(imovel));
    }

    [HttpGet("codigo/{codigo}")]
    public async Task<ActionResult<ImovelResponseDto>> GetPorCodigo(string codigo)
    {
        var imovel = await _context.Imoveis.Include(i => i.Selo).Include(i => i.Corretor).Include(i => i.Imagens).FirstOrDefaultAsync(i => i.Codigo == codigo);
        if (imovel == null) return NotFound();
        return Ok(ToResponseDto(imovel));
    }

    [HttpPost]
    [ServiceFilter(typeof(AdminApiKeyFilter))]
    public async Task<ActionResult<ImovelResponseDto>> Criar(ImovelCreateDto dto)
    {
        if (!await _context.Corretores.AnyAsync(c => c.Id == dto.CorretorId)) return BadRequest("CorretorId nao encontrado.");
        if (dto.SeloId.HasValue && !await _context.Selos.AnyAsync(s => s.Id == dto.SeloId.Value)) return BadRequest("SeloId nao encontrado.");
        var total = await _context.Imoveis.CountAsync();
        var slugBase = GerarSlug(dto.Nome);
        var slug = slugBase;
        var contador = 1;
        while (await _context.Imoveis.AnyAsync(i => i.Slug == slug)) { contador++; slug = $"{slugBase}-{contador}"; }

        var descricaoParagrafo1 = dto.DescricaoParagrafo1.Trim();
        var descricaoParagrafo2 = NormalizarParagrafo(dto.DescricaoParagrafo2);
        var descricaoParagrafo3 = NormalizarParagrafo(dto.DescricaoParagrafo3);
        var descricaoParagrafo4 = NormalizarParagrafo(dto.DescricaoParagrafo4);
        if (!ParagrafosEmSequencia(descricaoParagrafo2, descricaoParagrafo3, descricaoParagrafo4))
            return BadRequest("DescricaoParagrafo2, DescricaoParagrafo3 e DescricaoParagrafo4 devem ser preenchidos em sequencia, sem pular paragrafo.");
        if (!ImovelClassificacao.TryNormalizarCodigo(dto.TipoImovel, ImovelClassificacao.TiposPermitidos, out var tipoImovel))
            return BadRequest("TipoImovel invalido. Valores permitidos: casa, apartamento, terreno, cobertura, sitio, chacara e comercial.");
        if (!ImovelClassificacao.TryNormalizarCodigo(dto.PadraoImovel, ImovelClassificacao.PadroesPermitidos, out var padraoImovel))
            return BadRequest("PadraoImovel invalido. Valores permitidos: luxo, alto-padrao e padrao.");
        if (!ImovelClassificacao.TryNormalizarCodigo(dto.GaleriaLayout, ImovelClassificacao.GaleriasPermitidas, out var galeriaLayout))
            return BadRequest("GaleriaLayout invalido. Valores permitidos: lateral e palco.");
        var rotuloBusca = ImovelClassificacao.NormalizarRotuloBusca(dto.RotuloBusca);
        if (!ImovelSeo.TryNormalizarOgImagem(dto.OgImagemUrl, dto.OgImagemAlt, dto.OgImagemTipo, dto.OgImagemLargura, dto.OgImagemAltura, out var ogImagem, out _))
            return BadRequest("OgImagem invalida. Informe URL, alt, tipo, largura e altura, ou deixe todos vazios.");
        if (!ImovelSeo.TryNormalizarSeoTexto(dto.SeoTitulo, 80, out var seoTitulo))
            return BadRequest("SeoTitulo invalido. Use texto puro com ate 80 caracteres, ou deixe vazio.");
        if (!ImovelSeo.TryNormalizarSeoTexto(dto.SeoDescricao, 180, out var seoDescricao))
            return BadRequest("SeoDescricao invalida. Use texto puro com ate 180 caracteres, ou deixe vazio.");
        var imovel = new Imovel
        {
            Id = Guid.NewGuid(),
            Codigo = $"CDS-{(total + 1):D4}",
            Slug = slug,
            Nome = dto.Nome,
            Bairro = dto.Bairro,
            Cidade = dto.Cidade,
            Estado = dto.Estado,
            Uf = dto.Uf,
            TipoImovel = tipoImovel ?? "casa",
            PadraoImovel = padraoImovel ?? "alto-padrao",
            RotuloBusca = rotuloBusca,
            GaleriaLayout = galeriaLayout,
            OgImagemUrl = ogImagem?.Url,
            OgImagemAlt = ogImagem?.Alt,
            OgImagemTipo = ogImagem?.Tipo,
            OgImagemLargura = ogImagem?.Largura,
            OgImagemAltura = ogImagem?.Altura,
            SeoTitulo = seoTitulo,
            SeoDescricao = seoDescricao,
            SeloId = dto.SeloId,
            Preco = dto.Preco,
            PrecoNota = dto.PrecoNota,
            Suites = dto.Suites,
            AreaConstruida = dto.AreaConstruida,
            Vagas = dto.Vagas,
            Slogan = dto.Slogan,
            DescricaoParagrafo1 = descricaoParagrafo1,
            DescricaoParagrafo2 = descricaoParagrafo2,
            DescricaoParagrafo3 = descricaoParagrafo3,
            DescricaoParagrafo4 = descricaoParagrafo4,
            Destaques = dto.Destaques ?? new List<string>(),
            CorretorId = dto.CorretorId,
            Ativo = dto.Ativo,
            OrdemHome = dto.OrdemHome,
            CreatedAt = DateTime.UtcNow,
            Imagens = dto.Imagens.Select(img => new Imagem { Id = Guid.NewGuid(), Tipo = img.Tipo, Ordem = img.Ordem, IsPrincipal = img.IsPrincipal, Legenda = img.Legenda, Alt = img.Alt, Url = img.Url, FileName = img.FileName }).ToList()
        };
        _context.Imoveis.Add(imovel);
        await _context.SaveChangesAsync();
        await _context.Entry(imovel).Reference(i => i.Selo).LoadAsync();
        await _context.Entry(imovel).Reference(i => i.Corretor).LoadAsync();
        return CreatedAtAction(nameof(GetPorId), new { id = imovel.Id }, ToResponseDto(imovel));
    }

    [HttpPut("{id:guid}")]
    [ServiceFilter(typeof(AdminApiKeyFilter))]
    public async Task<IActionResult> Atualizar(Guid id, ImovelUpdateDto dto)
    {
        var imovel = await _context.Imoveis.Include(i => i.Imagens).FirstOrDefaultAsync(i => i.Id == id);
        if (imovel == null) return NotFound();
        if (!await _context.Corretores.AnyAsync(c => c.Id == dto.CorretorId)) return BadRequest("CorretorId nao encontrado.");
        if (dto.SeloId.HasValue && !await _context.Selos.AnyAsync(s => s.Id == dto.SeloId.Value)) return BadRequest("SeloId nao encontrado.");

        var descricaoParagrafo1 = dto.DescricaoParagrafo1.Trim();
        var descricaoParagrafo2 = NormalizarParagrafo(dto.DescricaoParagrafo2);
        var descricaoParagrafo3 = NormalizarParagrafo(dto.DescricaoParagrafo3);
        var descricaoParagrafo4 = NormalizarParagrafo(dto.DescricaoParagrafo4);
        if (!ParagrafosEmSequencia(descricaoParagrafo2, descricaoParagrafo3, descricaoParagrafo4))
            return BadRequest("DescricaoParagrafo2, DescricaoParagrafo3 e DescricaoParagrafo4 devem ser preenchidos em sequencia, sem pular paragrafo.");
        if (!ImovelClassificacao.TryNormalizarCodigo(dto.TipoImovel, ImovelClassificacao.TiposPermitidos, out var tipoImovel))
            return BadRequest("TipoImovel invalido. Valores permitidos: casa, apartamento, terreno, cobertura, sitio, chacara e comercial.");
        if (!ImovelClassificacao.TryNormalizarCodigo(dto.PadraoImovel, ImovelClassificacao.PadroesPermitidos, out var padraoImovel))
            return BadRequest("PadraoImovel invalido. Valores permitidos: luxo, alto-padrao e padrao.");
        if (!ImovelClassificacao.TryNormalizarCodigo(dto.GaleriaLayout, ImovelClassificacao.GaleriasPermitidas, out var galeriaLayout))
            return BadRequest("GaleriaLayout invalido. Valores permitidos: lateral e palco.");
        var rotuloBusca = ImovelClassificacao.NormalizarRotuloBusca(dto.RotuloBusca);
        if (!ImovelSeo.TryNormalizarOgImagem(dto.OgImagemUrl, dto.OgImagemAlt, dto.OgImagemTipo, dto.OgImagemLargura, dto.OgImagemAltura, out var ogImagem, out var ogImagemInformada))
            return BadRequest("OgImagem invalida. Informe URL, alt, tipo, largura e altura, ou deixe todos vazios.");
        if (!ImovelSeo.TryNormalizarSeoTexto(dto.SeoTitulo, 80, out var seoTitulo))
            return BadRequest("SeoTitulo invalido. Use texto puro com ate 80 caracteres, ou deixe vazio.");
        if (!ImovelSeo.TryNormalizarSeoTexto(dto.SeoDescricao, 180, out var seoDescricao))
            return BadRequest("SeoDescricao invalida. Use texto puro com ate 180 caracteres, ou deixe vazio.");
        imovel.Nome = dto.Nome; imovel.Bairro = dto.Bairro; imovel.Cidade = dto.Cidade; imovel.Estado = dto.Estado; imovel.Uf = dto.Uf;
        imovel.SeloId = dto.SeloId; imovel.Preco = dto.Preco; imovel.PrecoNota = dto.PrecoNota; imovel.Suites = dto.Suites; imovel.AreaConstruida = dto.AreaConstruida; imovel.Vagas = dto.Vagas;
        if (tipoImovel != null) imovel.TipoImovel = tipoImovel;
        if (padraoImovel != null) imovel.PadraoImovel = padraoImovel;
        if (dto.RotuloBusca != null) imovel.RotuloBusca = rotuloBusca;
        if (dto.GaleriaLayout != null) imovel.GaleriaLayout = galeriaLayout;
        if (ogImagemInformada)
        {
            imovel.OgImagemUrl = ogImagem?.Url;
            imovel.OgImagemAlt = ogImagem?.Alt;
            imovel.OgImagemTipo = ogImagem?.Tipo;
            imovel.OgImagemLargura = ogImagem?.Largura;
            imovel.OgImagemAltura = ogImagem?.Altura;
        }
        if (dto.SeoTitulo != null) imovel.SeoTitulo = seoTitulo;
        if (dto.SeoDescricao != null) imovel.SeoDescricao = seoDescricao;
        imovel.Slogan = dto.Slogan;
        imovel.DescricaoParagrafo1 = descricaoParagrafo1;
        imovel.DescricaoParagrafo2 = descricaoParagrafo2;
        imovel.DescricaoParagrafo3 = descricaoParagrafo3;
        imovel.DescricaoParagrafo4 = descricaoParagrafo4;
        imovel.Destaques = dto.Destaques ?? new List<string>();
        imovel.CorretorId = dto.CorretorId; imovel.Ativo = dto.Ativo; imovel.OrdemHome = dto.OrdemHome;

        var novasImagens = dto.Imagens.Select(img => new Imagem { Id = Guid.NewGuid(), ImovelId = imovel.Id, Tipo = img.Tipo, Ordem = img.Ordem, IsPrincipal = img.IsPrincipal, Legenda = img.Legenda, Alt = img.Alt, Url = img.Url, FileName = img.FileName }).ToList();
        _context.Imagens.RemoveRange(imovel.Imagens);
        imovel.Imagens = novasImagens;
        _context.Imagens.AddRange(novasImagens);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ServiceFilter(typeof(AdminApiKeyFilter))]
    public async Task<IActionResult> Deletar(Guid id)
    {
        var imovel = await _context.Imoveis.FindAsync(id);
        if (imovel == null) return NotFound();
        _context.Imoveis.Remove(imovel);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private static string? NormalizarParagrafo(string? paragrafo)
    {
        return string.IsNullOrWhiteSpace(paragrafo) ? null : paragrafo.Trim();
    }

    private static bool ParagrafosEmSequencia(string? paragrafo2, string? paragrafo3, string? paragrafo4)
    {
        return (paragrafo2 != null || (paragrafo3 == null && paragrafo4 == null))
            && (paragrafo3 != null || paragrafo4 == null);
    }
    private static ImovelResponseDto ToResponseDto(Imovel i)
    {
        return new ImovelResponseDto(i.Id, i.Codigo, i.Slug, i.Nome, i.Bairro, i.Cidade, i.Estado, i.Uf, i.TipoImovel, i.PadraoImovel, i.RotuloBusca, i.GaleriaLayout, i.OgImagemUrl, i.OgImagemAlt, i.OgImagemTipo, i.OgImagemLargura, i.OgImagemAltura, i.SeoTitulo, i.SeoDescricao, i.SeloId,
            i.Selo == null ? null : new SeloResponseDto(i.Selo.Id, i.Selo.Nome),
            i.Preco, i.PrecoNota, i.Suites, i.AreaConstruida, i.Vagas, i.Slogan,
            i.DescricaoParagrafo1, i.DescricaoParagrafo2, i.DescricaoParagrafo3, i.DescricaoParagrafo4,
            i.Destaques,
            i.CorretorId,
            i.Corretor == null ? null : new CorretorResponseDto(i.Corretor.Id, i.Corretor.Nome, i.Corretor.Cargo, i.Corretor.FotoUrl, i.Corretor.Creci, i.Corretor.Telefone),
            i.Ativo, i.OrdemHome, i.CreatedAt,
            i.Imagens.OrderBy(img => img.Ordem).Select(img => new ImagemResponseDto(img.Id, img.ImovelId, img.Tipo, img.Ordem, img.IsPrincipal, img.Legenda, img.Alt, img.Url, img.FileName)).ToList());
    }

    private static ImovelCardDto ToCardDto(Imovel i)
    {
        var principal = i.Imagens.OrderBy(img => img.Ordem).FirstOrDefault(img => img.IsPrincipal) ?? i.Imagens.OrderBy(img => img.Ordem).FirstOrDefault();
        return new ImovelCardDto(i.Id, i.Codigo, i.Slug, i.Nome, i.Selo?.Nome, i.Preco, i.PrecoNota, i.Suites, i.AreaConstruida, i.Vagas, i.Bairro, i.Cidade, i.Uf, i.TipoImovel, i.PadraoImovel, i.RotuloBusca, i.OgImagemUrl, i.OgImagemAlt, i.OgImagemTipo, i.OgImagemLargura, i.OgImagemAltura, i.SeoTitulo, i.SeoDescricao, principal?.Url, principal?.Alt, i.Imagens.Count, i.OrdemHome);
    }

    private static string GerarSlug(string nome)
    {
        var semAcento = new string(nome.Normalize(NormalizationForm.FormD).Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());
        var slug = new string(semAcento.ToLower().Select(c => char.IsLetterOrDigit(c) ? c : '-').ToArray());
        while (slug.Contains("--")) slug = slug.Replace("--", "-");
        return slug.Trim('-');
    }
}
