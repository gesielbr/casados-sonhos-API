namespace CasaDosSonhos.Api.Models;

public class Evento
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid? ImovelId { get; set; }

    public Imovel? Imovel { get; set; }

    public string TipoEvento { get; set; } = string.Empty;

    public string? Pagina { get; set; }

    public string? SessionId { get; set; }

    public string? ClientId { get; set; }

    public string? UtmSource { get; set; }

    public string? UtmMedium { get; set; }

    public string? UtmCampaign { get; set; }

    public string? Gclid { get; set; }

    public string? Fbclid { get; set; }

    public string? Fbp { get; set; }

    public string? Fbc { get; set; }

    public string? GaClientId { get; set; }

    public string? GaSessionId { get; set; }

    public Guid? ExperimentoId { get; set; }

    public string? Variante { get; set; }

    public string? Referrer { get; set; }

    public string? UserAgent { get; set; }

    public string? IpHash { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
