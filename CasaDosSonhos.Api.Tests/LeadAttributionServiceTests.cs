using CasaDosSonhos.Api.Data;
using CasaDosSonhos.Api.Models;
using CasaDosSonhos.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CasaDosSonhos.Api.Tests;

public class LeadAttributionServiceTests
{
    private static readonly Guid CorretorPadraoId =
        Guid.Parse("155d4beb-7560-42c4-beff-3fc12f7437d0");

    private static AppDbContext CriarContexto()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static LeadAttributionService CriarServico(AppDbContext context)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["LeadAttribution:DefaultCorretorId"] = CorretorPadraoId.ToString()
            })
            .Build();

        return new LeadAttributionService(context, configuration);
    }

    [Fact]
    public async Task ResolverAsync_SemImovel_DeveUsarCorretorPadrao()
    {
        await using var context = CriarContexto();
        context.Corretores.Add(new Corretor
        {
            Id = CorretorPadraoId,
            Nome = "Gesiel Souza"
        });
        await context.SaveChangesAsync();

        var resultado = await CriarServico(context).ResolverAsync(null, null);

        Assert.Null(resultado.ImovelId);
        Assert.Equal(CorretorPadraoId, resultado.CorretorId);
    }

    [Fact]
    public async Task ResolverAsync_ComSlugDeImovel_DeveUsarIdsDoBanco()
    {
        await using var context = CriarContexto();
        var corretorId = Guid.NewGuid();
        var imovelId = Guid.NewGuid();

        context.Corretores.Add(new Corretor
        {
            Id = corretorId,
            Nome = "Corretor do imóvel"
        });
        context.Imoveis.Add(new Imovel
        {
            Id = imovelId,
            Codigo = "CDS-0001",
            Slug = "casa-teste",
            Nome = "Casa de teste",
            Bairro = "Centro",
            Cidade = "Garopaba",
            Uf = "SC",
            CorretorId = corretorId
        });
        await context.SaveChangesAsync();

        var resultado = await CriarServico(context)
            .ResolverAsync(null, "casa-teste");

        Assert.Equal(imovelId, resultado.ImovelId);
        Assert.Equal(corretorId, resultado.CorretorId);
    }

    [Fact]
    public async Task ResolverAsync_ComImovelIdInexistente_DeveRejeitar()
    {
        await using var context = CriarContexto();

        await Assert.ThrowsAsync<LeadAttributionException>(
            () => CriarServico(context).ResolverAsync(Guid.NewGuid(), null));
    }

    [Fact]
    public async Task ResolverAsync_ComImovelInativo_DeveRejeitar()
    {
        await using var context = CriarContexto();
        var corretorId = Guid.NewGuid();

        context.Corretores.Add(new Corretor
        {
            Id = corretorId,
            Nome = "Corretor"
        });
        context.Imoveis.Add(new Imovel
        {
            Id = Guid.NewGuid(),
            Codigo = "CDS-0002",
            Slug = "imovel-inativo",
            Nome = "Imóvel inativo",
            Bairro = "Centro",
            Cidade = "Garopaba",
            Uf = "SC",
            CorretorId = corretorId,
            Ativo = false
        });
        await context.SaveChangesAsync();

        await Assert.ThrowsAsync<LeadAttributionException>(
            () => CriarServico(context).ResolverAsync(null, "imovel-inativo"));
    }

    [Fact]
    public async Task ResolverAsync_SlugDesconhecido_DeveUsarCorretorPadrao()
    {
        await using var context = CriarContexto();
        context.Corretores.Add(new Corretor
        {
            Id = CorretorPadraoId,
            Nome = "Gesiel Souza"
        });
        await context.SaveChangesAsync();

        var resultado = await CriarServico(context)
            .ResolverAsync(null, "imovel-ainda-nao-cadastrado");

        Assert.Null(resultado.ImovelId);
        Assert.Equal(CorretorPadraoId, resultado.CorretorId);
    }
}
