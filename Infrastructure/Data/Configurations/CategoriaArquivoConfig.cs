using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class CategoriaArquivoConfig : IEntityTypeConfiguration<CategoriaArquivo>
    {
        public void Configure(EntityTypeBuilder<CategoriaArquivo> builder)
        {
            // Configuração da tabela
            builder.ToTable("CategoriaArquivos");

            // Chave primária
            builder.HasKey(c => c.Id);

            // Configuração das propriedades
            builder.Property(c => c.Nome)
                   .IsRequired()
                   .HasMaxLength(100)
                   .HasComment("Nome da categoria de arquivo");

            builder.Property(c => c.Descricao)
                   .HasMaxLength(255)
                   .HasComment("Descrição detalhada da categoria");


            // Índices para melhor performance
            builder.HasIndex(c => c.Nome)
                   .HasDatabaseName("IX_CategoriaArquivo_Nome")
                   .IsUnique();
        }
    }
}