namespace CasaDosSonhos.Api.Models;

public class Lead
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid? ImovelId { get; set; }

    public Imovel? Imovel { get; set; }

    public Guid? CorretorId { get; set; }

    public Corretor? Corretor { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Telefone { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Mensagem { get; set; }

    public string? Canal { get; set; }

    public string? UtmSource { get; set; }

    public string? UtmMedium { get; set; }

    public string? UtmCampaign { get; set; }

    public string? UtmTerm { get; set; }

    public string? UtmContent { get; set; }

    public string? Gclid { get; set; }

    public string? Fbclid { get; set; }

    public string? Fbp { get; set; }

    public string? Fbc { get; set; }

    public string? Gbraid { get; set; }

    public string? Wbraid { get; set; }

    public string? GaClientId { get; set; }

    public string? GaSessionId { get; set; }

    public string? HubspotUtk { get; set; }

    public string? HubspotContactId { get; set; }

    public string? HubspotDealId { get; set; }

    public string HubspotSyncStatus { get; set; } = "Pendente";

    public DateTime? HubspotSincronizadoEm { get; set; }

    public string? HubspotUltimoErro { get; set; }

    public Guid? ExperimentoId { get; set; }

    public string? Variante { get; set; }

    public string? TipoDeInteresse { get; set; }

    public string? ImovelDeInteresse { get; set; }

    public string? FormularioDeOrigem { get; set; }

    public string? OrigemDoLead { get; set; }

    public string? FaixaDeInvestimento { get; set; }

    public string? PaginaDeOrigem { get; set; }

    public string? Referrer { get; set; }

    public string? VisitorId { get; set; }

    public string? UserCity { get; set; }

    public string? UserRegion { get; set; }

    public string? UserCountry { get; set; }

    public string Status { get; set; } = "Novo";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
