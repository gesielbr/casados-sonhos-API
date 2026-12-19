using System.ComponentModel.DataAnnotations;

namespace CasaDosSonhos.Api.DTOs;

public record ImovelResponseDto(
    Guid Id,
    string Codigo,
    string Slug,
    string Nome,
    string Bairro,
    string Cidade,
    string? Estado,
    string Uf,
    Guid? SeloId,
    SeloResponseDto? Selo,
    decimal? Preco,
    string? PrecoNota,
    int? Suites,
    int? AreaConstruida,
    int? Vagas,
    string? Slogan,
    string DescricaoParagrafo1,
    string? DescricaoParagrafo2,
    string? DescricaoParagrafo3,
    string? DescricaoParagrafo4,
    List<string> Destaques,
    Guid CorretorId,
    CorretorResponseDto? Corretor,
    bool Ativo,
    int? OrdemHome,
    DateTime CreatedAt,
    List<ImagemResponseDto> Imagens
);

public record ImovelCardDto(
    Guid Id,
    string Codigo,
    string Slug,
    string Nome,
    string? SeloNome,
    decimal? Preco,
    string? PrecoNota,
    int? Suites,
    int? AreaConstruida,
    int? Vagas,
    string Bairro,
    string Cidade,
    string Uf,
    string? ImagemPrincipalUrl,
    string? ImagemPrincipalAlt,
    int TotalFotos,
    int? OrdemHome
);

public record ImovelCreateDto(
    [Required, MaxLength(150)] string Nome,
    [Required, MaxLength(100)] string Bairro,
    [Required, MaxLength(100)] string Cidade,
    [MaxLength(100)] string? Estado,
    [Required, MaxLength(2)] string Uf,
    Guid? SeloId,
    decimal? Preco,
    int? Suites,
    int? AreaConstruida,
    int? Vagas,
    [MaxLength(200)] string? Slogan,
    string DescricaoParagrafo1,
    string? DescricaoParagrafo2,
    string? DescricaoParagrafo3,
    string? DescricaoParagrafo4,
    List<string> Destaques,
    Guid CorretorId,
    bool Ativo,
    List<ImagemCreateDto> Imagens,
    [MaxLength(120)] string? PrecoNota = null,
    int? OrdemHome = null
);

public record ImovelUpdateDto(
    [Required, MaxLength(150)] string Nome,
    [Required, MaxLength(100)] string Bairro,
    [Required, MaxLength(100)] string Cidade,
    [MaxLength(100)] string? Estado,
    [Required, MaxLength(2)] string Uf,
    Guid? SeloId,
    decimal? Preco,
    int? Suites,
    int? AreaConstruida,
    int? Vagas,
    [MaxLength(200)] string? Slogan,
    string DescricaoParagrafo1,
    string? DescricaoParagrafo2,
    string? DescricaoParagrafo3,
    string? DescricaoParagrafo4,
    List<string> Destaques,
    Guid CorretorId,
    bool Ativo,
    List<ImagemCreateDto> Imagens,
    [MaxLength(120)] string? PrecoNota = null,
    int? OrdemHome = null
);

public record ImovelFiltroDto(
    string? Busca,
    string? Cidade,
    string? Bairro,
    Guid? SeloId,
    decimal? PrecoMin,
    decimal? PrecoMax,
    int? SuitesMin,
    bool? Ativo,
    int Pagina = 1,
    int TamanhoPagina = 12
);
