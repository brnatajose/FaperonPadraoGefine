using Core.Entities;
using Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class SindicatoConfig : IEntityTypeConfiguration<Sindicato>
    {
        public void Configure(EntityTypeBuilder<Sindicato> builder)
        {
            builder.ToTable("Sindicato");
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Nome).IsRequired().HasMaxLength(200);
            builder.Property(s => s.DataFundacao).IsRequired();
            builder.Property(s => s.DataFiliacaoFederacao).IsRequired(false);
            builder.Property(s => s.DataRegistroMTE).IsRequired(false);
            builder.Property(s => s.NumeroRegistroMTE).HasMaxLength(50);
            builder.Property(s => s.DataRegistroCartorio).IsRequired(false);
            builder.Property(s => s.ExtensaoBase).HasMaxLength(500); 
            builder.Property(s => s.Logo).HasMaxLength(255);

            // Relacionamentos
            builder.HasOne(s => s.Endereco)
                   .WithOne()
                   .HasForeignKey<Sindicato>(s => s.EnderecoId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.ChapaEleita)
                   .WithMany()
                   .HasForeignKey(s => s.ChapaId)
                   .OnDelete(DeleteBehavior.Restrict);


            // Adicionamos uma condição para filtrar apenas contatos do tipo Sindicato
            builder.HasMany(s => s.Contatos)
    .WithOne(c => c.Sindicato)  // Specify navigation property
    .HasForeignKey(c => c.SindicatoId)
    .OnDelete(DeleteBehavior.Cascade);

            // Demais relacionamentos (mantidos conforme original)
            builder.HasMany(s => s.Associados)
                   .WithOne(a => a.Sindicato)
                   .HasForeignKey(a => a.SindicatoId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(s => s.ContasBancarias)
                   .WithOne(c => c.Sindicato)
                   .HasForeignKey(c => c.SindicatoId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(s => s.Colaboradores)
                   .WithOne(c => c.Sindicato)
                   .HasForeignKey(c => c.SindicatoId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(s => s.Eventos)
                   .WithOne(e => e.Sindicato)
                   .HasForeignKey(e => e.SindicatoId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(s => s.Produtos)
                   .WithOne(p => p.Sindicato)
                   .HasForeignKey(p => p.SindicatoId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Índices
            builder.HasIndex(s => s.Nome).IsUnique();
            builder.HasIndex(s => s.NumeroRegistroMTE);
            builder.HasIndex(s => s.DataFundacao);
        }
    }
}