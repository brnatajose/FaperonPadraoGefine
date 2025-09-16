using Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Data.Configurations
{
    public class PropriedadeProdutoConfig : IEntityTypeConfiguration<PropriedadeProduto>
    {
        public void Configure(EntityTypeBuilder<PropriedadeProduto> builder)
        {
            builder.ToTable("PropriedadeProduto");

            // Definir chave primária composta
            builder.HasKey(pp => new { pp.PropriedadeRuralId, pp.ProdutoId });

            // Configurar relacionamento com PropriedadeRural
            builder.HasOne(pp => pp.PropriedadeRural)
                   .WithMany(p => p.ProdutosCultivados)
                   .HasForeignKey(pp => pp.PropriedadeRuralId)
                   .OnDelete(DeleteBehavior.Cascade); // Alterado para Cascade

            // Configurar relacionamento com Produto
            builder.HasOne(pp => pp.Produto)
                   .WithMany(p => p.PropriedadesRurais)
                   .HasForeignKey(pp => pp.ProdutoId)
                   .OnDelete(DeleteBehavior.Cascade); // Alterado para Cascade
        }
    }
}