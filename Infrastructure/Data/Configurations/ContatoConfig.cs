using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class ContatoConfig : IEntityTypeConfiguration<Contato>
    {
        public void Configure(EntityTypeBuilder<Contato> builder)
        {
            builder.ToTable("Contato");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Tipo)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(50);

            builder.Property(c => c.Valor)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.TipoEntidade)
                   .HasConversion<string>()
                   .HasMaxLength(50);

            builder.HasOne(c => c.Sindicato)
           .WithMany(s => s.Contatos)
           .HasForeignKey(c => c.SindicatoId)
           .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.Integrante)
           .WithMany(s => s.Contatos)
           .HasForeignKey(c => c.IntegranteId)
           .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.Associado)
                .WithMany(a => a.Contatos)
                .HasForeignKey(c => c.AssociadoId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.Fornecedor)
                .WithMany(f => f.Contatos)
                .HasForeignKey(c => c.FornecedorId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(c => c.Tipo);
            builder.HasIndex(c => c.Valor);
        }
    }
}
