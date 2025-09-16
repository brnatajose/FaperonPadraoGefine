using Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

public class ProdutoConfig : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.ToTable("Produto");
        builder.HasKey(p => p.Id);

        // Configuração explícita das propriedades
        builder.Property(p => p.Nome)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(p => p.InformacaoAdicional)
               .HasMaxLength(500);

        // Relacionamento com Sindicato - FORMA CORRETA
        builder.HasOne(p => p.Sindicato)
               .WithMany(s => s.Produtos) // Especifica a navegação inversa
               .HasForeignKey(p => p.SindicatoId)
               .OnDelete(DeleteBehavior.Restrict);

        // Relacionamento com PropriedadeProduto
        builder.HasMany(p => p.PropriedadesRurais)
               .WithOne(pp => pp.Produto)
               .HasForeignKey(pp => pp.ProdutoId)
               .OnDelete(DeleteBehavior.Cascade);

        // Índices
        builder.HasIndex(p => p.Nome);
        builder.HasIndex(p => p.SindicatoId);
    }
}