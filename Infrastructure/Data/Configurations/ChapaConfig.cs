using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class ChapaConfig : IEntityTypeConfiguration<Chapa>
    {
        public void Configure(EntityTypeBuilder<Chapa> builder)
        {
            // Configuração da tabela
            builder.ToTable("Chapa");

            // Chave primária
            builder.HasKey(c => c.Id);

            // Configuração das propriedades
            builder.Property(c => c.NomeChapa)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.DataEleicao);

            builder.Property(c => c.DataPosse);

            builder.Property(c => c.InicioMandato);

            builder.Property(c => c.FimMandato);

            // Relacionamento com Sindicato
            builder.HasOne(c => c.Sindicato)
                   .WithMany(s => s.Chapas) // Assumindo que Sindicato tem ICollection<Chapa>
                   .HasForeignKey(c => c.SindicatoId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento com Integrantes (1-N)
            builder.HasMany(c => c.Integrantes)
                   .WithOne(i => i.Chapa)
                   .HasForeignKey(i => i.ChapaId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Índices para melhor performance
            builder.HasIndex(c => new { c.NomeChapa, c.SindicatoId }).IsUnique();
            builder.HasIndex(c => c.DataEleicao);
        }
    }
}