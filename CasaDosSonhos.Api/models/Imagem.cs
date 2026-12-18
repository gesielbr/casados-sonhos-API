namespace CasaDosSonhos.Api.Models;

public class Imagem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ImovelId { get; set; }

    public Imovel Imovel { get; set; } = null!;

    public string Tipo { get; set; } = string.Empty;

    public int Ordem { get; set; }

    public bool IsPrincipal { get; set; } = false;

    public string? Legenda { get; set; }

    public string? Alt { get; set; }

    public string Url { get; set; } = string.Empty;

    public string? FileName { get; set; }
}