namespace CasaDosSonhos.Api.Models;

public class Canal
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Nome { get; set; } = string.Empty;

    public bool Ativo { get; set; } = true;
}
