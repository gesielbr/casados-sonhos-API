namespace CasaDosSonhos.Api.Models;

public class SiteConfig
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string NomeSite { get; set; } = "Casa dos Sonhos";

    public string Slogan { get; set; } = string.Empty;

    public string Titulo { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;

    public string Telefone { get; set; } = string.Empty;

    public string Whatsapp { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? EnderecoRua { get; set; }

    public string? EnderecoNumero { get; set; }

    public string? EnderecoBairro { get; set; }

    public string? EnderecoCidade { get; set; }

    public string? EnderecoEstado { get; set; }

    public string? EnderecoUf { get; set; }

    public string? EnderecoCep { get; set; }

    public string? Instagram { get; set; }

    public string? Facebook { get; set; }

    public string? Youtube { get; set; }

    public string? Linkedin { get; set; }

    public string? Tiktok { get; set; }

    public string? HorarioAtendimento { get; set; }

    public string? LogoUrl { get; set; }

    public string? Ga4MeasurementId { get; set; }

    public string? GtmContainerId { get; set; }

    public string? MetaPixelId { get; set; }

    public string? HubspotPortalId { get; set; }

    public ICollection<Destaque> Destaques { get; set; } = new List<Destaque>();
}