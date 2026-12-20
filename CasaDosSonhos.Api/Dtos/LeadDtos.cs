using System.ComponentModel.DataAnnotations;
using CasaDosSonhos.Api.Validation;

namespace CasaDosSonhos.Api.DTOs;

public record LeadResponseDto(
    Guid Id,
    Guid? ImovelId,
    Guid? CorretorId,
    string Nome,
    string Telefone,
    string? Email,
    string? Mensagem,
    string? Canal,
    string? UtmSource,
    string? UtmMedium,
    string? UtmCampaign,
    string? UtmTerm,
    string? UtmContent,
    string? Gclid,
    string? Fbclid,
    string? Fbp,
    string? Fbc,
    string? Gbraid,
    string? Wbraid,
    string? GaClientId,
    string? GaSessionId,
    string? HubspotUtk,
    Guid? ExperimentoId,
    string? Variante,
    string Status,
    DateTime CreatedAt,
    string? TipoDeInteresse,
    string? ImovelDeInteresse,
    string? FormularioDeOrigem,
    string? OrigemDoLead,
    string? FaixaDeInvestimento
);

public record LeadCreateDto(
    [Required, MaxLength(100)] string Nome,
    [Required, MaxLength(30), InternationalPhone(ErrorMessage = "Informe um telefone valido com codigo do pais, se for internacional.")] string Telefone,
    [Required, EmailAddress, MaxLength(100)] string Email,
    [MaxLength(2000)] string? Mensagem,
    Guid? ImovelId,
    Guid? CorretorId,
    [MaxLength(100)] string? Canal,
    [MaxLength(100)] string? UtmSource,
    [MaxLength(100)] string? UtmMedium,
    [MaxLength(100)] string? UtmCampaign,
    [MaxLength(100)] string? UtmTerm,
    [MaxLength(100)] string? UtmContent,
    [MaxLength(100)] string? Gclid,
    [MaxLength(100)] string? Fbclid,
    [MaxLength(100)] string? Fbp,
    [MaxLength(100)] string? Fbc,
    [MaxLength(100)] string? Gbraid,
    [MaxLength(100)] string? Wbraid,
    [MaxLength(100)] string? GaClientId,
    [MaxLength(100)] string? GaSessionId,
    [MaxLength(100)] string? HubspotUtk,
    Guid? ExperimentoId,
    [MaxLength(100)] string? Variante,
    [MaxLength(100)] string? TipoDeInteresse,
    [MaxLength(200)] string? ImovelDeInteresse,
    [MaxLength(100)] string? FormularioDeOrigem,
    [MaxLength(100)] string? OrigemDoLead,
    [MaxLength(100)] string? FaixaDeInvestimento,
    [MaxLength(150)] string? ImovelSlug,
    [MaxLength(200)] string? Website
);



