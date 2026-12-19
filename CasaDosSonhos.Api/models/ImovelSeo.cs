namespace CasaDosSonhos.Api.Models;

public sealed record ImovelOgImagem(
    string Url,
    string Alt,
    string Tipo,
    int Largura,
    int Altura);

public static class ImovelSeo
{
    private static readonly string[] TiposOgPermitidos =
    {
        "image/jpeg",
        "image/png",
        "image/webp"
    };

    public static bool TryNormalizarOgImagem(
        string? url,
        string? alt,
        string? tipo,
        int? largura,
        int? altura,
        out ImovelOgImagem? ogImagem,
        out bool informado)
    {
        informado = url != null
            || alt != null
            || tipo != null
            || largura != null
            || altura != null;

        ogImagem = null;

        if (!informado)
        {
            return true;
        }

        var urlNormalizada = NormalizarTexto(url);
        var altNormalizado = NormalizarTexto(alt);
        var tipoNormalizado = NormalizarTexto(tipo)?.ToLowerInvariant();

        var limpar = urlNormalizada == null
            && altNormalizado == null
            && tipoNormalizado == null
            && (largura == null || largura == 0)
            && (altura == null || altura == 0);

        if (limpar)
        {
            return true;
        }

        if (urlNormalizada == null
            || altNormalizado == null
            || tipoNormalizado == null
            || largura == null
            || altura == null
            || largura <= 0
            || altura <= 0
            || largura > 10000
            || altura > 10000)
        {
            return false;
        }

        if (!UrlValida(urlNormalizada)
            || !TiposOgPermitidos.Contains(tipoNormalizado))
        {
            return false;
        }

        ogImagem = new ImovelOgImagem(
            urlNormalizada,
            altNormalizado,
            tipoNormalizado,
            largura.Value,
            altura.Value);

        return true;
    }

    public static bool TryNormalizarSeoTexto(
        string? valor,
        int maximo,
        out string? normalizado)
    {
        normalizado = null;

        if (valor == null)
        {
            return true;
        }

        var texto = string.Join(
            " ",
            valor.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

        if (texto.Length == 0)
        {
            return true;
        }

        if (texto.Length > maximo
            || texto.Contains('<')
            || texto.Contains('>'))
        {
            return false;
        }

        normalizado = texto;
        return true;
    }

    private static string? NormalizarTexto(string? valor)
    {
        return string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
    }

    private static bool UrlValida(string url)
    {
        if (url.Any(char.IsWhiteSpace))
        {
            return false;
        }

        return (url.StartsWith('/') && !url.StartsWith("//", StringComparison.Ordinal))
            || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
    }
}
