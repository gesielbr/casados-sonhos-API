namespace CasaDosSonhos.Api.Models;

public class Cliente
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Nome { get; set; } = string.Empty;

    public string Telefone { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Origem { get; set; }

    public string LifecycleStage { get; set; } = "Lead";

    public Guid? LeadId { get; set; }

    public Lead? Lead { get; set; }

    public Guid? ImovelInteresseId { get; set; }

    public Imovel? ImovelInteresse { get; set; }

    public Guid? CorretorId { get; set; }

    public Corretor? Corretor { get; set; }

    public decimal? ValorNegociacao { get; set; }

    public DateTime? DataConversao { get; set; }

    public string? UtmSource { get; set; }

    public string? UtmMedium { get; set; }

    public string? UtmCampaign { get; set; }

    public string? Gclid { get; set; }

    public string? Fbclid { get; set; }

    public string? GaClientId { get; set; }

    public string? GaSessionId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
