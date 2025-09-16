using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class DependenteConfig : IEntityTypeConfiguration<Dependente>
    {
        public void Configure(EntityTypeBuilder<Dependente> builder)
        {
            // Configuração da tabela (singular conforme solicitado)
            builder.ToTable("Dependente");

            // Chave primária
            builder.HasKey(d => d.Id);

            // Configuração das propriedades
            builder.Property(d => d.Nome)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(d => d.RelacaoParental)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(50);

            builder.Property(d => d.DataNascimento)
                   .IsRequired();

            builder.Property(d => d.TrabalhaNaPropriedade)
                   .IsRequired()
                   .HasDefaultValue(false);

            // Relacionamento com Associado
            builder.HasOne(d => d.Associado)
                   .WithMany(a => a.Dependentes) // Mantendo singular
                   .HasForeignKey(d => d.AssociadoId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Índices para melhor performance
            builder.HasIndex(d => d.Nome);
            builder.HasIndex(d => d.RelacaoParental);
        }
    }
}