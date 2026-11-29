namespace CasaDosSonhos.Api.Models;

public class Destaque
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid SiteConfigId { get; set; }

    public SiteConfig SiteConfig { get; set; } = null!;

    public int Ordem { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;
}