using CasaDosSonhos.Api.Data;
using CasaDosSonhos.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CasaDosSonhos.Api.Services;

public sealed class LeadAttributionException(string message) : Exception(message);

public sealed record LeadAttributionResult(Guid? ImovelId, Guid CorretorId);

public class LeadAttributionService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public LeadAttributionService(
        AppDbContext context,
        IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<LeadAttributionResult> ResolverAsync(
        Guid? imovelId,
        string? imovelSlug,
        CancellationToken cancellationToken = default)
    {
        Imovel? imovel = null;

        if (imovelId.HasValue)
        {
            imovel = await _context.Imoveis
                .FirstOrDefaultAsync(i => i.Id == imovelId.Value, cancellationToken);

            if (imovel is null)
                throw new LeadAttributionException("O imóvel informado não foi encontrado.");

            if (!imovel.Ativo)
                throw new LeadAttributionException("O imóvel informado não está disponível.");

            if (!string.IsNullOrWhiteSpace(imovelSlug) &&
                !string.Equals(imovel.Slug, imovelSlug.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new LeadAttributionException("O identificador e o slug do imóvel não correspondem.");
        }
        else if (!string.IsNullOrWhiteSpace(imovelSlug))
        {
            var slug = imovelSlug.Trim().ToLowerInvariant();

            imovel = await _context.Imoveis
                .FirstOrDefaultAsync(i => i.Slug == slug, cancellationToken);

            if (imovel is not null && !imovel.Ativo)
                throw new LeadAttributionException("O imóvel informado não está disponível.");
        }

        if (imovel is not null)
        {
            var corretorDoImovelExiste = await _context.Corretores
                .AnyAsync(c => c.Id == imovel.CorretorId, cancellationToken);

            if (!corretorDoImovelExiste)
                throw new InvalidOperationException(
                    "O imóvel encontrado possui um corretor inválido.");

            return new LeadAttributionResult(imovel.Id, imovel.CorretorId);
        }

        var corretorPadraoConfigurado =
            _configuration["LeadAttribution:DefaultCorretorId"];

        if (!Guid.TryParse(corretorPadraoConfigurado, out var corretorPadraoId))
            throw new InvalidOperationException(
                "LeadAttribution:DefaultCorretorId não foi configurado corretamente.");

        var corretorPadraoExiste = await _context.Corretores
            .AnyAsync(c => c.Id == corretorPadraoId, cancellationToken);

        if (!corretorPadraoExiste)
            throw new InvalidOperationException(
                "O corretor padrão configurado não existe no banco de dados.");

        return new LeadAttributionResult(null, corretorPadraoId);
    }
}
