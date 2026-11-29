namespace CasaDosSonhos.Api.Dtos;

public class CorretorCreateDto
{
    public string Nome { get; set; } = "";
    public string Creci { get; set; } = "";
    public string Telefone { get; set; } = "";
    public string? Cargo { get; set; }
    public string? FotoUrl { get; set; }
}
