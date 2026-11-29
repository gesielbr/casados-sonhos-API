namespace CasaDosSonhos.Api.Models;

public class EmailEnviado
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid? ClienteId { get; set; }

    public Cliente? Cliente { get; set; }

    public Guid? LeadId { get; set; }

    public Lead? Lead { get; set; }

    public string TipoEmail { get; set; } = string.Empty;

    public string? Assunto { get; set; }

    public string Status { get; set; } = "Enviado";

    public DateTime? EnviadoEm { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
