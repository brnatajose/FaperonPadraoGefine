using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class DocumentoConfig : IEntityTypeConfiguration<Documento>
    {
        public void Configure(EntityTypeBuilder<Documento> builder)
        {
            // Configuração da tabela (no singular)
            builder.ToTable("Documento");

            // Chave primária
            builder.HasKey(d => d.Id);

            // Configuração das propriedades
            builder.Property(d => d.Numero)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(d => d.Data)
                   .IsRequired();

            builder.Property(d => d.Assunto)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(d => d.Destinatario)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(d => d.Responsavel)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(d => d.Tipo)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(50);

            // Índices para melhor performance
            builder.HasIndex(d => d.Numero).IsUnique();
            builder.HasIndex(d => d.Data);
            builder.HasIndex(d => d.Tipo);
            builder.HasIndex(d => d.Destinatario);
        }
    }
}