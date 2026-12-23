using System.ComponentModel.DataAnnotations;

namespace CasaDosSonhos.Api.DTOs;

public record CorretorResponseDto(
    Guid Id,
    string Nome,
    string? Cargo,
    string? FotoUrl,
    string Creci,
    string Telefone,
    string? Email,
    string? HubspotOwnerId,
    bool Ativo,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record CorretorPublicoDto(
    Guid Id,
    string Nome,
    string? Cargo,
    string? FotoUrl,
    string Creci
);

public record CorretorCreateDto(
    [Required, MaxLength(100)] string Nome,
    [MaxLength(100)] string? Cargo,
    [MaxLength(500)] string? FotoUrl,
    [Required, MaxLength(30)] string Creci,
    [Required, MaxLength(30)] string Telefone,
    [MaxLength(150)] string? Email = null,
    [MaxLength(50)] string? HubspotOwnerId = null,
    bool Ativo = true
);

public record CorretorUpdateDto(
    [Required, MaxLength(100)] string Nome,
    [MaxLength(100)] string? Cargo,
    [MaxLength(500)] string? FotoUrl,
    [Required, MaxLength(30)] string Creci,
    [Required, MaxLength(30)] string Telefone,
    [MaxLength(150)] string? Email = null,
    [MaxLength(50)] string? HubspotOwnerId = null,
    bool? Ativo = null
);
