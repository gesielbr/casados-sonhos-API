using CasaDosSonhos.Api.Data;
using CasaDosSonhos.Api.Models;
using CasaDosSonhos.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace CasaDosSonhos.Api.Tests;

public class LeadAttributionServiceTests
{
    private static AppDbContext CriarContexto()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static LeadAttributionService CriarServico(AppDbContext context)
    {
        return new LeadAttributionService(context);
    }

    private static Corretor CriarCorretor(Guid id)
    {
        return new Corretor
        {
            Id = id,
            Nome = "Corretor do imóvel"
        };
    }

    private static Imovel CriarImovel(
        Guid id,
        string slug,
        Guid corretorId,
        bool ativo = true)
    {
        return new Imovel
        {
            Id = id,
            Codigo = "CDS-TESTE",
            Slug = slug,
            Nome = "Casa de teste",
            Bairro = "Centro",
            Cidade = "Garopaba",
            Uf = "SC",
            CorretorId = corretorId,
            Ativo = ativo
        };
    }

    [Fact]
    public async Task ResolverAsync_LeadDaHomeSemImovel_DeveRetornarSemCorretor()
    {
        await using var context = CriarContexto();

        var resultado = await CriarServico(context)
            .ResolverAsync(null, null, "home");

        Assert.Null(resultado.ImovelId);
        Assert.Null(resultado.CorretorId);
    }

    [Fact]
    public async Task ResolverAsync_ComSlugDeImovel_DeveUsarIdsDoBanco()
    {
        await using var context = CriarContexto();
        var corretorId = Guid.NewGuid();
        var imovelId = Guid.NewGuid();

        context.Corretores.Add(CriarCorretor(corretorId));
        context.Imoveis.Add(CriarImovel(imovelId, "casa-teste", corretorId));
        await context.SaveChangesAsync();

        var resultado = await CriarServico(context)
            .ResolverAsync(null, "casa-teste", "imovel");

        Assert.Equal(imovelId, resultado.ImovelId);
        Assert.Equal(corretorId, resultado.CorretorId);
    }

    [Fact]
    public async Task ResolverAsync_SemImovelForaDaHome_DeveRejeitar()
    {
        await using var context = CriarContexto();

        await Assert.ThrowsAsync<LeadAttributionException>(
            () => CriarServico(context).ResolverAsync(null, null, "imovel"));
    }

    [Fact]
    public async Task ResolverAsync_LeadDaHomeComImovelInformado_DeveRejeitar()
    {
        await using var context = CriarContexto();

        await Assert.ThrowsAsync<LeadAttributionException>(
            () => CriarServico(context).ResolverAsync(null, "casa-teste", "home"));
    }

    [Fact]
    public async Task ResolverAsync_ComImovelIdInexistente_DeveRejeitar()
    {
        await using var context = CriarContexto();

        await Assert.ThrowsAsync<LeadAttributionException>(
            () => CriarServico(context).ResolverAsync(Guid.NewGuid(), null, "imovel"));
    }

    [Fact]
    public async Task ResolverAsync_ComSlugDesconhecido_DeveRejeitar()
    {
        await using var context = CriarContexto();

        await Assert.ThrowsAsync<LeadAttributionException>(
            () => CriarServico(context).ResolverAsync(null, "imovel-inexistente", "imovel"));
    }

    [Fact]
    public async Task ResolverAsync_ComImovelInativo_DeveRejeitar()
    {
        await using var context = CriarContexto();
        var corretorId = Guid.NewGuid();

        context.Corretores.Add(CriarCorretor(corretorId));
        context.Imoveis.Add(CriarImovel(
            Guid.NewGuid(),
            "imovel-inativo",
            corretorId,
            ativo: false));
        await context.SaveChangesAsync();

        await Assert.ThrowsAsync<LeadAttributionException>(
            () => CriarServico(context).ResolverAsync(null, "imovel-inativo", "imovel"));
    }

    [Fact]
    public async Task ResolverAsync_ComCorretorInvalido_DeveRejeitar()
    {
        await using var context = CriarContexto();

        context.Imoveis.Add(CriarImovel(
            Guid.NewGuid(),
            "casa-sem-corretor-valido",
            Guid.NewGuid()));
        await context.SaveChangesAsync();

        await Assert.ThrowsAsync<LeadAttributionException>(
            () => CriarServico(context).ResolverAsync(
                null,
                "casa-sem-corretor-valido",
                "imovel"));
    }
    [Fact]
    public async Task ResolverAsync_ComCorretorInativo_DeveRejeitar()
    {
        await using var context = CriarContexto();
        var corretorId = Guid.NewGuid();
        var corretor = CriarCorretor(corretorId);
        corretor.Ativo = false;

        context.Corretores.Add(corretor);
        context.Imoveis.Add(CriarImovel(
            Guid.NewGuid(),
            "casa-corretor-inativo",
            corretorId));
        await context.SaveChangesAsync();

        await Assert.ThrowsAsync<LeadAttributionException>(
            () => CriarServico(context).ResolverAsync(
                null,
                "casa-corretor-inativo",
                "imovel"));
    }
}
