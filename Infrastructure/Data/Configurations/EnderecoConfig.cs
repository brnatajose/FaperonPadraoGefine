using Core.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class EnderecoConfig : IEntityTypeConfiguration<Endereco>
    {
        public void Configure(EntityTypeBuilder<Endereco> builder)
        {
            // Configuração da tabela (singular)
            builder.ToTable("Endereco");

            // Chave primária
            builder.HasKey(e => e.Id);

            // Configuração das propriedades
            builder.Property(e => e.Logradouro)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(e => e.Numero)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(e => e.Complemento)
                   .HasMaxLength(100); // Opcional

            builder.Property(e => e.Bairro)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(e => e.Cep)
                   .IsRequired()
                   .HasMaxLength(10)
                   .IsFixedLength();

            builder.Property(e => e.Cidade)
                   .IsRequired()
                   .HasMaxLength(100);

            // Índices para melhor performance
            builder.HasIndex(e => e.Cep);
            builder.HasIndex(e => e.Cidade);
            builder.HasIndex(e => e.Bairro);
        }
    }
}