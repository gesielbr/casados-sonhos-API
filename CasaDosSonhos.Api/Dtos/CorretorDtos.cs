using System.ComponentModel.DataAnnotations;

namespace CasaDosSonhos.Api.DTOs;

public record CorretorResponseDto(
    Guid Id,
    string Nome,
    string? Cargo,
    string? FotoUrl,
    string Creci,
    string Telefone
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
    [Required, MaxLength(30)] string Telefone
);

public record CorretorUpdateDto(
    [Required, MaxLength(100)] string Nome,
    [MaxLength(100)] string? Cargo,
    [MaxLength(500)] string? FotoUrl,
    [Required, MaxLength(30)] string Creci,
    [Required, MaxLength(30)] string Telefone
);
