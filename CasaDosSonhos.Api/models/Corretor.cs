namespace CasaDosSonhos.Api.Models;

public class Corretor
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Nome { get; set; } = string.Empty;

    public string? Cargo { get; set; }

    public string? FotoUrl { get; set; }

    public string Creci { get; set; } = string.Empty;

    public string Telefone { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? HubspotOwnerId { get; set; }

    public bool Ativo { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Imovel> Imoveis { get; set; } = new List<Imovel>();
}
