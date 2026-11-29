namespace CasaDosSonhos.Api.DTOs;

public record PagedResultDto<T>(
    List<T> Itens,
    int Pagina,
    int TamanhoPagina,
    int TotalItens,
    int TotalPaginas
);