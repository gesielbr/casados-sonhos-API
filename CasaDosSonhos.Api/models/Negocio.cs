namespace CasaDosSonhos.Api.Models;

public class Negocio
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid LeadId { get; set; }

    public Lead? Lead { get; set; }

    public Guid? ClienteId { get; set; }

    public Cliente? Cliente { get; set; }

    public Guid? ImovelId { get; set; }

    public Imovel? Imovel { get; set; }

    public Guid? CorretorId { get; set; }

    public Corretor? Corretor { get; set; }

    public Guid? EstagioFunilId { get; set; }

    public EstagioFunil? EstagioFunil { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string? HubspotDealId { get; set; }

    public string? HubspotContactId { get; set; }

    public string? HubspotPipelineId { get; set; }

    public string? HubspotStageId { get; set; }

    public decimal? Valor { get; set; }

    public decimal? ValorSolicitado { get; set; }

    public decimal? Probabilidade { get; set; }

    public decimal? ValorPonderado { get; set; }

    public string? Origem { get; set; }

    public string? TipoNegocio { get; set; }

    public string? TipoImovelNegociado { get; set; }

    public string? Prioridade { get; set; }

    public string? Descricao { get; set; }

    public DateTime? DataPrevistaFechamento { get; set; }

    public DateTime? DataFechamento { get; set; }

    public string StatusSincronizacao { get; set; } = "Pendente";

    public DateTime? SincronizadoEm { get; set; }

    public string? UltimoErroSincronizacao { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
