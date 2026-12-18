using System.ComponentModel.DataAnnotations;

namespace CasaDosSonhos.Api.DTOs;

public record ImagemResponseDto(
    Guid Id,
    Guid ImovelId,
    string Tipo,
    int Ordem,
    bool IsPrincipal,
    string? Legenda,
    string? Alt,
    string Url,
    string? FileName
);

public record ImagemCreateDto(
    [Required, MaxLength(100)] string Tipo,
    int Ordem,
    bool IsPrincipal,
    [MaxLength(100)] string? Legenda,
    [Required, MaxLength(500)] string Url,
    [MaxLength(200)] string? FileName,
    [MaxLength(200)] string? Alt = null
);

public record ImagemUpdateDto(
    [Required, MaxLength(100)] string Tipo,
    int Ordem,
    bool IsPrincipal,
    [MaxLength(100)] string? Legenda,
    [Required, MaxLength(500)] string Url,
    [MaxLength(200)] string? FileName,
    [MaxLength(200)] string? Alt = null
);
