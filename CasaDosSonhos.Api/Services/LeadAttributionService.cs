using CasaDosSonhos.Api.Data;
using CasaDosSonhos.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CasaDosSonhos.Api.Services;

public sealed class LeadAttributionException(string message) : Exception(message);

public sealed record LeadAttributionResult(Guid? ImovelId, Guid? CorretorId, Imovel? Imovel = null, Corretor? Corretor = null);

public class LeadAttributionService
{
    private readonly AppDbContext _context;

    public LeadAttributionService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<LeadAttributionResult> ResolverAsync(
        Guid? imovelId,
        string? imovelSlug,
        string? formularioDeOrigem,
        CancellationToken cancellationToken = default)
    {
        var origem = formularioDeOrigem?.Trim();
        var ehLeadDaHome = string.Equals(
            origem,
            "home",
            StringComparison.OrdinalIgnoreCase);
        var temImovelInformado =
            imovelId.HasValue ||
            !string.IsNullOrWhiteSpace(imovelSlug);

        if (!temImovelInformado)
        {
            if (ehLeadDaHome)
                return new LeadAttributionResult(null, null);

            throw new LeadAttributionException(
                "Informe o imóvel para associar o lead a um corretor.");
        }

        if (ehLeadDaHome)
        {
            throw new LeadAttributionException(
                "Lead da home não deve ser associado a um imóvel.");
        }

        Imovel? imovel;

        if (imovelId.HasValue)
        {
            imovel = await _context.Imoveis
                .FirstOrDefaultAsync(i => i.Id == imovelId.Value, cancellationToken);

            if (imovel is null)
                throw new LeadAttributionException("O imóvel informado não foi encontrado.");

            if (!string.IsNullOrWhiteSpace(imovelSlug) &&
                !string.Equals(imovel.Slug, imovelSlug.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new LeadAttributionException("O identificador e o slug do imóvel não correspondem.");
        }
        else
        {
            var slug = imovelSlug!.Trim().ToLowerInvariant();

            imovel = await _context.Imoveis
                .FirstOrDefaultAsync(i => i.Slug == slug, cancellationToken);

            if (imovel is null)
                throw new LeadAttributionException("O imóvel informado não foi encontrado.");
        }

        if (!imovel.Ativo)
            throw new LeadAttributionException("O imóvel informado não está disponível.");

        var corretor = await _context.Corretores
            .FirstOrDefaultAsync(c => c.Id == imovel.CorretorId, cancellationToken);

        if (corretor is null || !corretor.Ativo)
        {
            throw new LeadAttributionException(
                "O imovel informado nao possui um corretor valido e ativo.");
        }

        return new LeadAttributionResult(imovel.Id, imovel.CorretorId, imovel, corretor);
    }
}
