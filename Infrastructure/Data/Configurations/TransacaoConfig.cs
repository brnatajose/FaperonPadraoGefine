using Core.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class TransacaoConfig : IEntityTypeConfiguration<Transacao>
    {
        public void Configure(EntityTypeBuilder<Transacao> builder)
        {
            // Configuração da tabela (singular)
            builder.ToTable("Transacao");

            // Chave primária
            builder.HasKey(t => t.Id);

            // Configuração das propriedades
            builder.Property(t => t.NumeroDocumento)
                   .HasMaxLength(50);

            builder.Property(t => t.FormaPagamento)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(50);

            builder.Property(t => t.Descricao)
                   .HasMaxLength(200);

            builder.Property(t => t.DataPagamento)
                   .IsRequired();

            builder.Property(t => t.Valor)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(t => t.Observacoes)
                   .HasMaxLength(500); // Opcional

            builder.Property(t => t.Tipo)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(50);

            builder.Property(t => t.ParteRelacionada)
                   .HasMaxLength(200); // Opcional

            builder.Property(t => t.DestinoRecurso)
                   .HasMaxLength(200); // Opcional

            // Relacionamento com Sindicato
            builder.HasOne(t => t.Sindicato)
                   .WithMany(s => s.Transacoes)
                   .HasForeignKey(t => t.CodigoSindicato)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento com ContaBancaria
            builder.HasOne(t => t.ContaBancaria)
                   .WithMany(c => c.Transacoes)
                   .HasForeignKey(t => t.ContaBancariaId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Índices para melhor performance
            builder.HasIndex(t => t.NumeroDocumento);
            builder.HasIndex(t => t.DataPagamento);
            builder.HasIndex(t => t.Valor);
            builder.HasIndex(t => t.Tipo);
            builder.HasIndex(t => t.CodigoSindicato);
        }
    }
}