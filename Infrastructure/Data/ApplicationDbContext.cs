using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data.Config;
using Infrastructure.Data.Configurations;
using Infrastructure.Data.Configurations.Identity;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Reflection;

namespace Infrastructure.Data
{

    public class ApplicationDbContext : IdentityDbContext<Usuario, IdentityRole, string>,
                                      IDataProtectionKeyContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options,
                                 IHttpContextAccessor? httpContextAccessor = null)
            : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        // Data Protection Keys
        public DbSet<DataProtectionKey> DataProtectionKeys { get; set; }

        // Entidades do Domínio
        public DbSet<Associado> Associados { get; set; }
        public DbSet<Documento> Documentos { get; set; }
        public DbSet<Evento> Eventos { get; set; }
        public DbSet<Sindicato> Sindicatos { get; set; }
        public DbSet<Endereco> Enderecos { get; set; }
        public DbSet<Contato> Contatos { get; set; }
        public DbSet<PropriedadeRural> PropriedadesRurais { get; set; }
        public DbSet<Transacao> Transacoes { get; set; }
        public DbSet<Dependente> Dependentes { get; set; }
        public DbSet<ContaBancaria> ContasBancarias { get; set; }
        public DbSet<Colaborador> Colaboradores { get; set; }
        public DbSet<Chapa> Chapas { get; set; }
        public DbSet<Integrante> IntegrantesChapa { get; set; }
        public DbSet<LoginAudit> LoginAudits { get; set; }
        public DbSet<LoginAttempt> LoginAttempts { get; set; }
        public DbSet<CategoriaArquivo> CategoriaArquivos { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Fornecedor> Fornecedores { get; set; }
        public DbSet<PropriedadeProduto> ProdutosCultivados { get; set; }
        public DbSet<Relatorio> Relatorios { get; set; }



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<DataProtectionKey>(b =>
            {
                b.ToTable("DataProtectionKeys");
                b.Property(k => k.FriendlyName).HasMaxLength(255);
            });

            builder.ApplyConfiguration(new AssociadoConfig());
            builder.ApplyConfiguration(new SindicatoConfig());
            builder.ApplyConfiguration(new TransacaoConfig());
            builder.ApplyConfiguration(new UsuarioConfig());
            builder.ApplyConfiguration(new EventoConfig());
            builder.ApplyConfiguration(new CategoriaArquivoConfig());
            builder.ApplyConfiguration(new DocumentoConfig());
            builder.ApplyConfiguration(new ContatoConfig());
            builder.ApplyConfiguration(new PropriedadeRuralConfig());
            builder.ApplyConfiguration(new DependenteConfig());
            builder.ApplyConfiguration(new ContaBancariaConfig());
            builder.ApplyConfiguration(new ColaboradorConfig());
            builder.ApplyConfiguration(new ChapaConfig());
            builder.ApplyConfiguration(new IntegranteConfig());
            builder.ApplyConfiguration(new PropriedadeProdutoConfig());
            builder.ApplyConfiguration(new ProdutoConfig());
            builder.ApplyConfiguration(new FornecedorConfig());
            builder.ApplyConfiguration(new LoginAuditConfig());
            builder.ApplyConfiguration(new RelatorioConfig());



            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        }
        public override int SaveChanges()
        {
            AplicarAuditoria();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            AplicarAuditoria();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void AplicarAuditoria()
        {
            var sindicatoId = TryObterSindicatoId();
            var now = DateTime.Now;

            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is BaseEntity &&
                           (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entry in entries)
            {
                AtualizarEntidade(entry, sindicatoId, now);
            }
        }

        private Guid? TryObterSindicatoId()
        {
            var context = _httpContextAccessor?.HttpContext;

            if (context?.User?.Identity?.IsAuthenticated == true)
            {
                var claim = context.User.FindFirst("SindicatoId");
                if (claim != null && Guid.TryParse(claim.Value, out Guid parsedId))
                {
                    return parsedId;
                }
            }

            return null;
        }

        private void AtualizarEntidade(EntityEntry entry, Guid? sindicatoId, DateTime now)
        {
            if (entry.Entity is not BaseEntity entity) return;

            entity.DataAtualizacao = now;

            if (entry.State == EntityState.Added)
            {
                entity.DataCriacao = now;

                if (sindicatoId.HasValue &&
                    entry.Entity is IHasSindicato hasSindicato &&
                    hasSindicato.SindicatoId == Guid.Empty)
                {
                    hasSindicato.SindicatoId = sindicatoId.Value;
                }
            }
        }
    }

}