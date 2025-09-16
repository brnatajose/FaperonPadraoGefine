using Core.Entities;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.Identity
{
    public class UsuarioConfig : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("AspNetUsers");

            builder.Property(u => u.NomeCompleto)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(u => u.TipoUsuario)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(20);

            // Relacionamento com Sindicato
            builder.HasOne(u => u.Sindicato)
                   .WithMany()
                   .HasForeignKey(u => u.SindicatoId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Restrict);



            // Índices para campos customizados
            builder.HasIndex(u => u.NomeCompleto);
            builder.HasIndex(u => u.TipoUsuario);
            builder.HasIndex(u => u.SindicatoId);
        }
    }
}