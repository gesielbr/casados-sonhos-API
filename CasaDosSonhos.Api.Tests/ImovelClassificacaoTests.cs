using CasaDosSonhos.Api.Models;

namespace CasaDosSonhos.Api.Tests;

public class ImovelClassificacaoTests
{
    [Theory]
    [InlineData(" CASA ", "casa")]
    [InlineData("Terreno", "terreno")]
    [InlineData("comercial", "comercial")]
    public void TryNormalizarCodigo_NormalizaTipoValido(string valor, string esperado)
    {
        var valido = ImovelClassificacao.TryNormalizarCodigo(
            valor,
            ImovelClassificacao.TiposPermitidos,
            out var normalizado);

        Assert.True(valido);
        Assert.Equal(esperado, normalizado);
    }

    [Fact]
    public void TryNormalizarCodigo_RejeitaTipoDesconhecido()
    {
        var valido = ImovelClassificacao.TryNormalizarCodigo(
            "mansao",
            ImovelClassificacao.TiposPermitidos,
            out _);

        Assert.False(valido);
    }

    [Fact]
    public void TryNormalizarCodigo_AceitaNuloParaPreservarOuUsarDefault()
    {
        var valido = ImovelClassificacao.TryNormalizarCodigo(
            null,
            ImovelClassificacao.PadroesPermitidos,
            out var normalizado);

        Assert.True(valido);
        Assert.Null(normalizado);
    }

    [Theory]
    [InlineData("  Apartamento frente mar  ", "Apartamento frente mar")]
    [InlineData("   ", null)]
    [InlineData(null, null)]
    public void NormalizarRotuloBusca_TrimEClear(string? valor, string? esperado)
    {
        Assert.Equal(esperado, ImovelClassificacao.NormalizarRotuloBusca(valor));
    }
}
