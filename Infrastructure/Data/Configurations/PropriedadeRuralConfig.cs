using Core.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class PropriedadeRuralConfig : IEntityTypeConfiguration<PropriedadeRural>
    {
        public void Configure(EntityTypeBuilder<PropriedadeRural> builder)
        {
            // Configuração da tabela (singular)
            builder.ToTable("PropriedadeRural");

            // Chave primária
            builder.HasKey(p => p.Id);

            // Configuração das propriedades
            builder.Property(p => p.NomePropriedade)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(p => p.QuantidadeHectares)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(p => p.Municipio)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(p => p.Ccir)
                   .HasMaxLength(50); // Opcional

            builder.Property(p => p.Matricula)
                   .HasMaxLength(50); // Opcional

            builder.Property(p => p.Comarca)
                   .HasMaxLength(100); // Opcional

            builder.Property(p => p.NumeroIncra)
                   .HasMaxLength(50); // Opcional

            builder.Property(p => p.PossuiFuncionarios)
                   .IsRequired()
                   .HasDefaultValue(false);

            // Relacionamento com Associado
            builder.HasOne(p => p.Associado)
                   .WithMany(a => a.Propriedades) // Mantendo singular
                   .HasForeignKey(p => p.AssociadoId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Índices para melhor performance
            builder.HasIndex(p => p.NomePropriedade);
            builder.HasIndex(p => p.Municipio);
            builder.HasIndex(p => p.Ccir);
            builder.HasIndex(p => p.NumeroIncra);
        }
    }
}