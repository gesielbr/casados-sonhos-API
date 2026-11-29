namespace CasaDosSonhos.Api.Models;

public class Campanha
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Nome { get; set; } = string.Empty;

    public string? Canal { get; set; }

    public string? UtmCampaign { get; set; }

    public string? UtmSource { get; set; }

    public string? UtmMedium { get; set; }

    public DateTime? DataInicio { get; set; }

    public DateTime? DataFim { get; set; }

    public decimal? Orcamento { get; set; }

    public bool Ativo { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
