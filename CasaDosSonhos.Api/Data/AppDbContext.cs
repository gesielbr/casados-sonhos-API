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
            e.Property(x => x.Status).HasMaxLength(50);
            e.Property(x => x.TipoDeInteresse).HasMaxLength(100);
            e.Property(x => x.ImovelDeInteresse).HasMaxLength(200);
            e.Property(x => x.OrigemDoLead).HasMaxLength(100);
            e.Property(x => x.FaixaDeInvestimento).HasMaxLength(100);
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
        });

        modelBuilder.Entity<WebhookLog>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Destino).IsRequired().HasMaxLength(50);
            e.Property(x => x.TipoEvento).IsRequired().HasMaxLength(100);
            e.Property(x => x.Status).HasMaxLength(50);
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
