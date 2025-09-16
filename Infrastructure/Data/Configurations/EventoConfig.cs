using Core.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class EventoConfig : IEntityTypeConfiguration<Evento>
    {
        public void Configure(EntityTypeBuilder<Evento> builder)
        {
            // Configuração da tabela (singular)
            builder.ToTable("Evento");

            // Chave primária
            builder.HasKey(e => e.Id);

            // Configuração das propriedades
            builder.Property(e => e.NomeEvento)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(e => e.TipoEvento)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(50);

            builder.Property(e => e.DataInicio)
                   .IsRequired();

            builder.Property(e => e.DataFim)
                   .IsRequired();

            builder.Property(e => e.LocalRealizacao)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(e => e.Responsavel)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(e => e.Observacoes)
                   .HasMaxLength(500); // Opcional

            // Relacionamento com Sindicato
            builder.HasOne(e => e.Sindicato)
                   .WithMany(s => s.Eventos)
                   .HasForeignKey(e => e.SindicatoId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Índices para melhor performance
            builder.HasIndex(e => e.NomeEvento);
            builder.HasIndex(e => e.TipoEvento);
            builder.HasIndex(e => e.DataInicio);
            builder.HasIndex(e => e.DataFim);
        }
    }
}