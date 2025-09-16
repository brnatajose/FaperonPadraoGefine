using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class ColaboradorConfig : IEntityTypeConfiguration<Colaborador>
    {
        public void Configure(EntityTypeBuilder<Colaborador> builder)
        {
            // Configuração da tabela
            builder.ToTable("Colaborador");

            // Chave primária
            builder.HasKey(c => c.Id);

            // Configuração das propriedades
            builder.Property(c => c.Foto)
                   .IsRequired(false)
                   .HasMaxLength(255);

            builder.Property(c => c.Nome)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.Funcao)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.DataAdmissao)
                   .IsRequired();

            builder.Property(c => c.DataNascimento)
                   .IsRequired();

            builder.Property(c => c.CPF)
                   .IsRequired()
                   .HasMaxLength(14)
                   .IsFixedLength();

            builder.Property(c => c.RG)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(c => c.OrgaoEmissor)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(c => c.Profissao)
                   .IsRequired(false)
                   .HasMaxLength(100);

            builder.Property(c => c.Naturalidade)
                   .IsRequired()
                   .HasMaxLength(100);

            // Relacionamento com Endereco
            builder.HasOne(c => c.Endereco)
                   .WithMany()
                   .HasForeignKey(c => c.EnderecoId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento com Sindicato
            builder.HasOne(c => c.Sindicato)
                   .WithMany(s => s.Colaboradores)
                   .HasForeignKey(c => c.SindicatoId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Índices para melhor performance
            builder.HasIndex(c => c.CPF).IsUnique();
            builder.HasIndex(c => c.RG).IsUnique();
            builder.HasIndex(c => c.Nome);
            builder.HasIndex(c => c.Funcao);
        }
    }
}