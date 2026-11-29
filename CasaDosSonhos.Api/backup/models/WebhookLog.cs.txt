namespace CasaDosSonhos.Api.Models;

public class WebhookLog
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Destino { get; set; } = string.Empty;

    public string TipoEvento { get; set; } = string.Empty;

    public Guid? LeadId { get; set; }

    public Guid? EventoId { get; set; }

    public string? Payload { get; set; }

    public string Status { get; set; } = "Enviado";

    public int Tentativas { get; set; } = 1;

    public string? Resposta { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
