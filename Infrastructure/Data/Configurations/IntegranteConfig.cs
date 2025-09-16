using Core.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class IntegranteConfig : IEntityTypeConfiguration<Integrante>
    {
        public void Configure(EntityTypeBuilder<Integrante> builder)
        {
            builder.ToTable("Integrante");
            builder.HasKey(i => i.Id);

            builder.Property(i => i.Nome).IsRequired().HasMaxLength(100);
            builder.Property(i => i.Cargo).IsRequired().HasConversion<string>().HasMaxLength(50);
            builder.Property(i => i.DataNascimento).IsRequired();
            builder.Property(i => i.CPF).IsRequired().HasMaxLength(14).IsFixedLength();
            builder.Property(i => i.InscricaoEstadual).HasMaxLength(20);

            builder.HasOne(i => i.Chapa)
                   .WithMany(c => c.Integrantes)
                   .HasForeignKey(i => i.ChapaId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(i => i.CPF).IsUnique();
            builder.HasIndex(i => i.Nome);
            builder.HasIndex(i => i.Cargo);

            builder.HasMany(s => s.Contatos)
    .WithOne(c => c.Integrante)  // Specify navigation property
    .HasForeignKey(c => c.IntegranteId)
    .OnDelete(DeleteBehavior.Cascade);

        }
    }
}