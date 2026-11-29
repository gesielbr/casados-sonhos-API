namespace CasaDosSonhos.Api.Models;

public class Selo
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Nome { get; set; } = string.Empty;

    public ICollection<Imovel> Imoveis { get; set; } = new List<Imovel>();
}