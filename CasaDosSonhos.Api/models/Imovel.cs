namespace CasaDosSonhos.Api.Models;

public class Imovel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Codigo { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string Nome { get; set; } = string.Empty;

    public string Bairro { get; set; } = string.Empty;

    public string Cidade { get; set; } = string.Empty;

    public string? Estado { get; set; }

    public string Uf { get; set; } = string.Empty;

    public string TipoImovel { get; set; } = "casa";

    public string PadraoImovel { get; set; } = "alto-padrao";

    public string? RotuloBusca { get; set; }

    public string? GaleriaLayout { get; set; }

    public string? OgImagemUrl { get; set; }

    public string? OgImagemAlt { get; set; }

    public string? OgImagemTipo { get; set; }

    public int? OgImagemLargura { get; set; }

    public int? OgImagemAltura { get; set; }

    public string? SeoTitulo { get; set; }

    public string? SeoDescricao { get; set; }

    public Guid? SeloId { get; set; }

    public Selo? Selo { get; set; }

    public decimal? Preco { get; set; }

    public string? PrecoNota { get; set; }

    public int? Suites { get; set; }

    public int? AreaConstruida { get; set; }

    public int? Vagas { get; set; }

    public string? Slogan { get; set; }

    public string DescricaoParagrafo1 { get; set; } = string.Empty;

    public string? DescricaoParagrafo2 { get; set; }

    public string? DescricaoParagrafo3 { get; set; }

    public string? DescricaoParagrafo4 { get; set; }

    public List<string> Destaques { get; set; } = new();

    public Guid CorretorId { get; set; }

    public Corretor Corretor { get; set; } = null!;

    public bool Ativo { get; set; } = true;

    public int? OrdemHome { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Imagem> Imagens { get; set; } = new List<Imagem>();
}