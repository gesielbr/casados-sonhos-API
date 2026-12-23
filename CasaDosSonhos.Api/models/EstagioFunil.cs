namespace CasaDosSonhos.Api.Models;

public class EstagioFunil
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Nome { get; set; } = string.Empty;

    public int Ordem { get; set; }

    public bool Ativo { get; set; } = true;

    public string? HubspotPipelineId { get; set; }

    public string? HubspotStageId { get; set; }

    public decimal? Probabilidade { get; set; }

    public bool EhFechado { get; set; }

    public bool EhGanho { get; set; }
}
