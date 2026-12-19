namespace CasaDosSonhos.Api.Models;

public static class ImovelClassificacao
{
    public static readonly string[] TiposPermitidos =
    {
        "casa",
        "apartamento",
        "terreno",
        "cobertura",
        "sitio",
        "chacara",
        "comercial"
    };

    public static readonly string[] PadroesPermitidos =
    {
        "luxo",
        "alto-padrao",
        "padrao"
    };

    public static readonly string[] GaleriasPermitidas =
    {
        "lateral",
        "palco"
    };

    public static bool TryNormalizarCodigo(
        string? valor,
        IEnumerable<string> valoresPermitidos,
        out string? normalizado)
    {
        normalizado = string.IsNullOrWhiteSpace(valor)
            ? null
            : valor.Trim().ToLowerInvariant();

        return normalizado is null || valoresPermitidos.Contains(normalizado);
    }

    public static string? NormalizarRotuloBusca(string? valor)
    {
        return string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
    }
}
