using CasaDosSonhos.Api.Models;

namespace CasaDosSonhos.Api.Tests;

public class ImovelSeoTests
{
    [Fact]
    public void TryNormalizarOgImagem_NormalizaConjuntoCompleto()
    {
        var valido = ImovelSeo.TryNormalizarOgImagem(
            " /img/og-casa-horizonte.jpg ",
            " Fachada da Casa Horizonte ",
            " IMAGE/JPEG ",
            1200,
            630,
            out var ogImagem,
            out var informado);

        Assert.True(valido);
        Assert.True(informado);
        Assert.NotNull(ogImagem);
        Assert.Equal("/img/og-casa-horizonte.jpg", ogImagem.Url);
        Assert.Equal("Fachada da Casa Horizonte", ogImagem.Alt);
        Assert.Equal("image/jpeg", ogImagem.Tipo);
        Assert.Equal(1200, ogImagem.Largura);
        Assert.Equal(630, ogImagem.Altura);
    }

    [Fact]
    public void TryNormalizarOgImagem_TudoNuloPreservaAtual()
    {
        var valido = ImovelSeo.TryNormalizarOgImagem(
            null,
            null,
            null,
            null,
            null,
            out var ogImagem,
            out var informado);

        Assert.True(valido);
        Assert.False(informado);
        Assert.Null(ogImagem);
    }

    [Fact]
    public void TryNormalizarOgImagem_ConjuntoVazioLimpaAtual()
    {
        var valido = ImovelSeo.TryNormalizarOgImagem(
            "",
            " ",
            "",
            0,
            0,
            out var ogImagem,
            out var informado);

        Assert.True(valido);
        Assert.True(informado);
        Assert.Null(ogImagem);
    }

    [Fact]
    public void TryNormalizarOgImagem_RejeitaConjuntoParcial()
    {
        var valido = ImovelSeo.TryNormalizarOgImagem(
            "/img/og-casa.jpg",
            null,
            null,
            null,
            null,
            out _,
            out var informado);

        Assert.False(valido);
        Assert.True(informado);
    }

    [Theory]
    [InlineData("http://example.com/og.jpg", "Fachada", "image/jpeg", 1200, 630)]
    [InlineData("/img/og.gif", "Fachada", "image/gif", 1200, 630)]
    [InlineData("/img/og.jpg", "Fachada", "image/jpeg", 0, 630)]
    [InlineData("/img/og.jpg", "Fachada", "image/jpeg", 1200, 0)]
    public void TryNormalizarOgImagem_RejeitaValoresInvalidos(
        string url,
        string alt,
        string tipo,
        int largura,
        int altura)
    {
        var valido = ImovelSeo.TryNormalizarOgImagem(
            url,
            alt,
            tipo,
            largura,
            altura,
            out _,
            out _);

        Assert.False(valido);
    }

    [Fact]
    public void TryNormalizarSeoTexto_NormalizaEspacosEQuebras()
    {
        var valido = ImovelSeo.TryNormalizarSeoTexto(
            "  Casa  de luxo\n em   Garopaba  ",
            80,
            out var normalizado);

        Assert.True(valido);
        Assert.Equal("Casa de luxo em Garopaba", normalizado);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void TryNormalizarSeoTexto_VazioViraNulo(string? valor)
    {
        var valido = ImovelSeo.TryNormalizarSeoTexto(
            valor,
            80,
            out var normalizado);

        Assert.True(valido);
        Assert.Null(normalizado);
    }

    [Theory]
    [InlineData("<strong>Casa</strong>", 80)]
    [InlineData("123456", 5)]
    public void TryNormalizarSeoTexto_RejeitaHtmlOuTextoLongo(
        string valor,
        int maximo)
    {
        var valido = ImovelSeo.TryNormalizarSeoTexto(
            valor,
            maximo,
            out _);

        Assert.False(valido);
    }
}
