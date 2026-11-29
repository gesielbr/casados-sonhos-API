using System.ComponentModel.DataAnnotations;

namespace CasaDosSonhos.Api.DTOs;

public record SeloResponseDto(Guid Id, string Nome);

public record SeloCreateDto([Required, MaxLength(100)] string Nome);

public record SeloUpdateDto([Required, MaxLength(100)] string Nome);
