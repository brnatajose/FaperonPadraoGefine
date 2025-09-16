using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class ContaBancariaConfig : IEntityTypeConfiguration<ContaBancaria>
    {
        public void Configure(EntityTypeBuilder<ContaBancaria> builder)
        {
            // Configuração da tabela
            builder.ToTable("ContasBancarias");

            // Chave primária
            builder.HasKey(c => c.Id);

            // Configuração das propriedades
            builder.Property(c => c.Descricao)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.TipoConta)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(50);

            builder.Property(c => c.Banco)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.Agencia)
                   .IsRequired()
                   .HasMaxLength(10);

            builder.Property(c => c.NumeroConta)
                   .IsRequired()
                   .HasMaxLength(20);

            // Relacionamento com Sindicato
            builder.HasOne(c => c.Sindicato)
                   .WithMany(s => s.ContasBancarias)
                   .HasForeignKey(c => c.SindicatoId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Transacoes)
            .WithOne(t => t.ContaBancaria)
           .HasForeignKey(t => t.ContaBancariaId)
           .OnDelete(DeleteBehavior.Restrict);


            // Índices para melhor performance
            builder.HasIndex(c => new { c.Banco, c.Agencia, c.NumeroConta }).IsUnique();
            builder.HasIndex(c => c.Descricao);
            builder.HasIndex(c => c.TipoConta);
        }
    }
}