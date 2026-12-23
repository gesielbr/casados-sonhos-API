using Microsoft.EntityFrameworkCore;
using CasaDosSonhos.Api.Models;

namespace CasaDosSonhos.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Corretor> Corretores => Set<Corretor>();
    public DbSet<Imovel> Imoveis => Set<Imovel>();
    public DbSet<Imagem> Imagens => Set<Imagem>();
    public DbSet<Selo> Selos => Set<Selo>();
    public DbSet<SiteConfig> SiteConfigs => Set<SiteConfig>();
    public DbSet<Destaque> Destaques => Set<Destaque>();
    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Campanha> Campanhas => Set<Campanha>();
    public DbSet<ExperimentoAB> ExperimentosAB => Set<ExperimentoAB>();
    public DbSet<Evento> Eventos => Set<Evento>();
    public DbSet<Canal> Canais => Set<Canal>();
    public DbSet<EstagioFunil> EstagiosFunil => Set<EstagioFunil>();
    public DbSet<Negocio> Negocios => Set<Negocio>();
    public DbSet<WebhookLog> WebhookLogs => Set<WebhookLog>();
    public DbSet<EmailEnviado> EmailsEnviados => Set<EmailEnviado>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Corretor>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).IsRequired().HasMaxLength(150);
            e.Property(x => x.Creci).IsRequired().HasMaxLength(50);
            e.HasIndex(x => x.Creci).IsUnique();
            e.Property(x => x.Telefone).IsRequired().HasMaxLength(30);
            e.Property(x => x.Cargo).HasMaxLength(100);
            e.Property(x => x.FotoUrl).HasMaxLength(500);
            e.Property(x => x.Email).HasMaxLength(150);
            e.HasIndex(x => x.Email).IsUnique().HasFilter("\"Email\" IS NOT NULL");
            e.Property(x => x.HubspotOwnerId).HasMaxLength(50);
            e.HasIndex(x => x.HubspotOwnerId);
            e.Property(x => x.Ativo).IsRequired().HasDefaultValue(true);
            e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            e.HasIndex(x => x.Ativo);
        });

        modelBuilder.Entity<Selo>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).IsRequired().HasMaxLength(50);
            e.HasIndex(x => x.Nome).IsUnique();
        });

        modelBuilder.Entity<Imovel>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Codigo).IsRequired().HasMaxLength(30);
            e.HasIndex(x => x.Codigo).IsUnique();
            e.Property(x => x.Slug).IsRequired().HasMaxLength(150);
            e.HasIndex(x => x.Slug).IsUnique();
            e.Property(x => x.Nome).IsRequired().HasMaxLength(150);
            e.Property(x => x.Bairro).IsRequired().HasMaxLength(100);
            e.Property(x => x.Cidade).IsRequired().HasMaxLength(100);
            e.Property(x => x.Uf).IsRequired().HasMaxLength(2);
            e.Property(x => x.TipoImovel).IsRequired().HasMaxLength(30).HasDefaultValue("casa");
            e.Property(x => x.PadraoImovel).IsRequired().HasMaxLength(30).HasDefaultValue("alto-padrao");
            e.Property(x => x.RotuloBusca).HasMaxLength(80);
            e.Property(x => x.GaleriaLayout).HasMaxLength(20);
            e.Property(x => x.OgImagemUrl).HasMaxLength(500);
            e.Property(x => x.OgImagemAlt).HasMaxLength(200);
            e.Property(x => x.OgImagemTipo).HasMaxLength(30);
            e.Property(x => x.SeoTitulo).HasMaxLength(80);
            e.Property(x => x.SeoDescricao).HasMaxLength(180);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Imoveis_TipoImovel", "\"TipoImovel\" IN ('casa', 'apartamento', 'terreno', 'cobertura', 'sitio', 'chacara', 'comercial')");
                t.HasCheckConstraint("CK_Imoveis_PadraoImovel", "\"PadraoImovel\" IN ('luxo', 'alto-padrao', 'padrao')");
                t.HasCheckConstraint("CK_Imoveis_GaleriaLayout", "\"GaleriaLayout\" IS NULL OR \"GaleriaLayout\" IN ('lateral', 'palco')");
                t.HasCheckConstraint("CK_Imoveis_OgImagem", "(\"OgImagemUrl\" IS NULL AND \"OgImagemAlt\" IS NULL AND \"OgImagemTipo\" IS NULL AND \"OgImagemLargura\" IS NULL AND \"OgImagemAltura\" IS NULL) OR (\"OgImagemUrl\" IS NOT NULL AND \"OgImagemAlt\" IS NOT NULL AND \"OgImagemTipo\" IN ('image/jpeg', 'image/png', 'image/webp') AND \"OgImagemLargura\" > 0 AND \"OgImagemAltura\" > 0)");
            });
            e.Property(x => x.Preco).HasPrecision(18, 2);
            e.Property(x => x.PrecoNota).HasMaxLength(120);
            e.Property(x => x.DescricaoParagrafo1).IsRequired().HasMaxLength(1000);
            e.Property(x => x.DescricaoParagrafo2).HasMaxLength(1000);
            e.Property(x => x.DescricaoParagrafo3).HasMaxLength(1000);
            e.Property(x => x.DescricaoParagrafo4).HasMaxLength(1000);
            e.HasIndex(x => x.OrdemHome).IsUnique().HasFilter("\"OrdemHome\" IS NOT NULL");
            e.HasOne(x => x.Corretor).WithMany(x => x.Imoveis).HasForeignKey(x => x.CorretorId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Selo).WithMany(x => x.Imoveis).HasForeignKey(x => x.SeloId).OnDelete(DeleteBehavior.SetNull);
            e.HasMany(x => x.Imagens).WithOne(x => x.Imovel).HasForeignKey(x => x.ImovelId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Imagem>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Tipo).IsRequired().HasMaxLength(20);
            e.Property(x => x.Url).IsRequired().HasMaxLength(500);
            e.Property(x => x.Legenda).HasMaxLength(200);
            e.Property(x => x.Alt).HasMaxLength(200);
            e.Property(x => x.FileName).HasMaxLength(200);
            e.HasIndex(x => x.ImovelId).IsUnique().HasFilter("\"IsPrincipal\" = true");
            e.HasIndex(x => new { x.ImovelId, x.Ordem }).IsUnique();
        });

        modelBuilder.Entity<SiteConfig>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.NomeSite).IsRequired().HasMaxLength(100);
            e.Property(x => x.Slogan).IsRequired().HasMaxLength(200);
            e.Property(x => x.Titulo).IsRequired().HasMaxLength(200);
            e.HasMany(x => x.Destaques).WithOne(x => x.SiteConfig).HasForeignKey(x => x.SiteConfigId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Destaque>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Titulo).IsRequired().HasMaxLength(150);
            e.Property(x => x.Descricao).IsRequired().HasMaxLength(500);
        });

        modelBuilder.Entity<Lead>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).IsRequired().HasMaxLength(150);
            e.Property(x => x.Telefone).IsRequired().HasMaxLength(30);
            e.Property(x => x.Status).IsRequired().HasMaxLength(50);
            e.Property(x => x.TipoDeInteresse).HasMaxLength(100);
            e.Property(x => x.ImovelDeInteresse).HasMaxLength(200);
            e.Property(x => x.OrigemDoLead).HasMaxLength(100);
            e.Property(x => x.FaixaDeInvestimento).HasMaxLength(100);
            e.Property(x => x.PaginaDeOrigem).HasMaxLength(500);
            e.Property(x => x.Referrer).HasMaxLength(500);
            e.Property(x => x.HubspotSyncStatus).IsRequired().HasMaxLength(50).HasDefaultValue("Pendente");
            e.Property(x => x.HubspotUltimoErro).HasMaxLength(1000);
            e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            e.HasIndex(x => x.CreatedAt);
            e.HasIndex(x => x.Email);
            e.HasIndex(x => x.HubspotContactId);
            e.HasIndex(x => x.HubspotDealId).IsUnique().HasFilter("\"HubspotDealId\" IS NOT NULL");
            e.HasIndex(x => x.HubspotSyncStatus);
            e.HasIndex(x => x.VisitorId);
            e.HasIndex(x => x.FormularioDeOrigem);
            e.HasIndex(x => x.OrigemDoLead);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Leads_HubspotSyncStatus", "\"HubspotSyncStatus\" IN ('Pendente', 'Parcial', 'Sincronizado', 'Falha')");
                t.HasCheckConstraint("CK_Leads_ImovelCorretor", "(\"ImovelId\" IS NULL AND \"CorretorId\" IS NULL) OR (\"ImovelId\" IS NOT NULL AND \"CorretorId\" IS NOT NULL)");
            });
            e.HasOne(x => x.Imovel).WithMany().HasForeignKey(x => x.ImovelId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Corretor).WithMany().HasForeignKey(x => x.CorretorId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Cliente>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).IsRequired().HasMaxLength(150);
            e.Property(x => x.Telefone).IsRequired().HasMaxLength(30);
            e.Property(x => x.LifecycleStage).HasMaxLength(50);
            e.Property(x => x.ValorNegociacao).HasPrecision(18, 2);
            e.HasOne(x => x.Lead).WithMany().HasForeignKey(x => x.LeadId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.ImovelInteresse).WithMany().HasForeignKey(x => x.ImovelInteresseId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Corretor).WithMany().HasForeignKey(x => x.CorretorId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Campanha>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).IsRequired().HasMaxLength(150);
            e.Property(x => x.Orcamento).HasPrecision(18, 2);
        });

        modelBuilder.Entity<ExperimentoAB>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).IsRequired().HasMaxLength(150);
            e.Property(x => x.Pagina).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<Evento>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.TipoEvento).IsRequired().HasMaxLength(50);
            e.HasOne(x => x.Imovel).WithMany().HasForeignKey(x => x.ImovelId).OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(x => x.CreatedAt);
            e.HasIndex(x => x.TipoEvento);
        });

        modelBuilder.Entity<Canal>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).IsRequired().HasMaxLength(50);
            e.HasIndex(x => x.Nome).IsUnique();
        });

        modelBuilder.Entity<EstagioFunil>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).IsRequired().HasMaxLength(50);
            e.HasIndex(x => x.Nome).IsUnique();
            e.Property(x => x.HubspotPipelineId).HasMaxLength(100);
            e.Property(x => x.HubspotStageId).HasMaxLength(100);
            e.Property(x => x.Probabilidade).HasPrecision(5, 4);
            e.Property(x => x.EhFechado).IsRequired().HasDefaultValue(false);
            e.Property(x => x.EhGanho).IsRequired().HasDefaultValue(false);
            e.HasIndex(x => x.Ordem);
            e.HasIndex(x => new { x.HubspotPipelineId, x.HubspotStageId })
                .IsUnique()
                .HasFilter("\"HubspotPipelineId\" IS NOT NULL AND \"HubspotStageId\" IS NOT NULL");
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_EstagiosFunil_Probabilidade", "\"Probabilidade\" IS NULL OR (\"Probabilidade\" >= 0 AND \"Probabilidade\" <= 1)");
                t.HasCheckConstraint("CK_EstagiosFunil_GanhoFechado", "\"EhGanho\" = false OR \"EhFechado\" = true");
            });
            e.HasData(
                new EstagioFunil { Id = Guid.Parse("00000000-0000-0000-0000-000000000101"), Nome = "Novo lead", Ordem = 1, Ativo = true, HubspotPipelineId = "default", HubspotStageId = "1504084044", Probabilidade = 0.10m, EhFechado = false, EhGanho = false },
                new EstagioFunil { Id = Guid.Parse("00000000-0000-0000-0000-000000000102"), Nome = "Qualificação do comprador", Ordem = 2, Ativo = true, HubspotPipelineId = "default", HubspotStageId = "1504376669", Probabilidade = 0.10m, EhFechado = false, EhGanho = false },
                new EstagioFunil { Id = Guid.Parse("00000000-0000-0000-0000-000000000103"), Nome = "Seleção de propriedades", Ordem = 3, Ativo = true, HubspotPipelineId = "default", HubspotStageId = "1504376670", Probabilidade = 0.30m, EhFechado = false, EhGanho = false },
                new EstagioFunil { Id = Guid.Parse("00000000-0000-0000-0000-000000000104"), Nome = "Visualização de propriedades", Ordem = 4, Ativo = true, HubspotPipelineId = "default", HubspotStageId = "1504376671", Probabilidade = 0.40m, EhFechado = false, EhGanho = false },
                new EstagioFunil { Id = Guid.Parse("00000000-0000-0000-0000-000000000105"), Nome = "Rascunho da oferta", Ordem = 5, Ativo = true, HubspotPipelineId = "default", HubspotStageId = "1509286440", Probabilidade = 0.60m, EhFechado = false, EhGanho = false },
                new EstagioFunil { Id = Guid.Parse("00000000-0000-0000-0000-000000000106"), Nome = "Negociação", Ordem = 6, Ativo = true, HubspotPipelineId = "default", HubspotStageId = "1509153024", Probabilidade = 0.80m, EhFechado = false, EhGanho = false },
                new EstagioFunil { Id = Guid.Parse("00000000-0000-0000-0000-000000000107"), Nome = "Aprovação de empréstimos", Ordem = 7, Ativo = true, HubspotPipelineId = "default", HubspotStageId = "1509153025", Probabilidade = 0.90m, EhFechado = false, EhGanho = false },
                new EstagioFunil { Id = Guid.Parse("00000000-0000-0000-0000-000000000108"), Nome = "Propriedade vendida", Ordem = 8, Ativo = true, HubspotPipelineId = "default", HubspotStageId = "1509153026", Probabilidade = 1.00m, EhFechado = true, EhGanho = true },
                new EstagioFunil { Id = Guid.Parse("00000000-0000-0000-0000-000000000109"), Nome = "Negócio perdido", Ordem = 9, Ativo = true, HubspotPipelineId = "default", HubspotStageId = "1509153027", Probabilidade = 0.00m, EhFechado = true, EhGanho = false }
            );
        });

        modelBuilder.Entity<WebhookLog>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Destino).IsRequired().HasMaxLength(50);
            e.Property(x => x.TipoEvento).IsRequired().HasMaxLength(100);
            e.Property(x => x.Status).IsRequired().HasMaxLength(50);
            e.Property(x => x.IdempotencyKey).HasMaxLength(150);
            e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            e.HasIndex(x => x.LeadId);
            e.HasIndex(x => x.EventoId);
            e.HasIndex(x => new { x.Destino, x.Status });
            e.HasIndex(x => x.CreatedAt);
            e.HasIndex(x => x.ProximaTentativaEm);
            e.HasIndex(x => x.IdempotencyKey).IsUnique().HasFilter("\"IdempotencyKey\" IS NOT NULL");
            e.HasOne(x => x.Lead).WithMany().HasForeignKey(x => x.LeadId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Evento).WithMany().HasForeignKey(x => x.EventoId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Negocio>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).IsRequired().HasMaxLength(200);
            e.Property(x => x.HubspotDealId).HasMaxLength(50);
            e.Property(x => x.HubspotContactId).HasMaxLength(50);
            e.Property(x => x.HubspotPipelineId).HasMaxLength(100);
            e.Property(x => x.HubspotStageId).HasMaxLength(100);
            e.Property(x => x.Valor).HasPrecision(18, 2);
            e.Property(x => x.ValorSolicitado).HasPrecision(18, 2);
            e.Property(x => x.Probabilidade).HasPrecision(5, 4);
            e.Property(x => x.ValorPonderado).HasPrecision(18, 2);
            e.Property(x => x.Origem).HasMaxLength(100);
            e.Property(x => x.TipoNegocio).HasMaxLength(100);
            e.Property(x => x.TipoImovelNegociado).HasMaxLength(100);
            e.Property(x => x.Prioridade).HasMaxLength(50);
            e.Property(x => x.Descricao).HasMaxLength(2000);
            e.Property(x => x.StatusSincronizacao).IsRequired().HasMaxLength(50).HasDefaultValue("Pendente");
            e.Property(x => x.UltimoErroSincronizacao).HasMaxLength(1000);
            e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            e.HasIndex(x => x.LeadId).IsUnique();
            e.HasIndex(x => x.HubspotDealId).IsUnique().HasFilter("\"HubspotDealId\" IS NOT NULL");
            e.HasIndex(x => x.HubspotContactId);
            e.HasIndex(x => x.ClienteId);
            e.HasIndex(x => x.ImovelId);
            e.HasIndex(x => x.CorretorId);
            e.HasIndex(x => x.EstagioFunilId);
            e.HasIndex(x => x.StatusSincronizacao);
            e.HasIndex(x => x.CreatedAt);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Negocios_StatusSincronizacao", "\"StatusSincronizacao\" IN ('Pendente', 'Parcial', 'Sincronizado', 'Falha')");
                t.HasCheckConstraint("CK_Negocios_Probabilidade", "\"Probabilidade\" IS NULL OR (\"Probabilidade\" >= 0 AND \"Probabilidade\" <= 1)");
                t.HasCheckConstraint("CK_Negocios_Valores", "(\"Valor\" IS NULL OR \"Valor\" >= 0) AND (\"ValorSolicitado\" IS NULL OR \"ValorSolicitado\" >= 0) AND (\"ValorPonderado\" IS NULL OR \"ValorPonderado\" >= 0)");
            });
            e.HasOne(x => x.Lead).WithOne().HasForeignKey<Negocio>(x => x.LeadId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Cliente).WithMany().HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Imovel).WithMany().HasForeignKey(x => x.ImovelId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Corretor).WithMany().HasForeignKey(x => x.CorretorId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.EstagioFunil).WithMany().HasForeignKey(x => x.EstagioFunilId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<EmailEnviado>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.TipoEmail).IsRequired().HasMaxLength(100);
            e.Property(x => x.Status).HasMaxLength(50);
            e.HasOne(x => x.Cliente).WithMany().HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Lead).WithMany().HasForeignKey(x => x.LeadId).OnDelete(DeleteBehavior.SetNull);
        });
    }
}
