namespace CasaDosSonhos.Api.Models;

public class ExperimentoAB
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Nome { get; set; } = string.Empty;

    public string Pagina { get; set; } = string.Empty;

    public string VarianteA { get; set; } = string.Empty;

    public string VarianteB { get; set; } = string.Empty;

    public DateTime? DataInicio { get; set; }

    public DateTime? DataFim { get; set; }

    public string? Vencedor { get; set; }

    public bool Ativo { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
