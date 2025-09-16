using Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

public class FornecedorConfig : IEntityTypeConfiguration<Fornecedor>
{
    public void Configure(EntityTypeBuilder<Fornecedor> builder)
    {
        builder.ToTable("Fornecedor");
        builder.HasKey(f => f.Id);

        // Configurações de propriedade
        builder.Property(f => f.Nome)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(f => f.Segmento)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(f => f.Observacoes)
               .HasMaxLength(500);

        builder.Property(f => f.DataCadastro)
               .IsRequired()
               .HasDefaultValueSql("GETDATE()");

        // Relacionamento com Endereco
        builder.HasOne(f => f.Endereco)
               .WithMany()
               .HasForeignKey(f => f.EnderecoId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(f => f.Sindicato)
               .WithMany(s => s.Fornecedores)
               .HasForeignKey(f => f.SindicatoId)
               .OnDelete(DeleteBehavior.Restrict) // Alterado para Restrict
               .HasConstraintName("FK_Fornecedor_Sindicato");

        builder.HasMany(f => f.Contatos)
    .WithOne(c => c.Fornecedor)  // Specify navigation property
    .HasForeignKey(c => c.FornecedorId)
    .OnDelete(DeleteBehavior.Cascade);

        // Índices
        builder.HasIndex(f => f.Nome);
        builder.HasIndex(f => f.Segmento);
    }
}