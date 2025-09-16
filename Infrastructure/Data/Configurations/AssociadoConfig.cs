using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class AssociadoConfig : IEntityTypeConfiguration<Associado>
    {
        public void Configure(EntityTypeBuilder<Associado> builder)
        {
            builder.ToTable("Associado");
            builder.HasKey(a => a.Id);

            builder.Property(a => a.NumeroFiliacao).IsRequired();
            builder.Property(a => a.DataFiliação).IsRequired();
            builder.Property(a => a.Foto).HasMaxLength(255);
            builder.Property(a => a.Nome).IsRequired().HasMaxLength(100);
            builder.Property(a => a.Genero).HasMaxLength(20);
            builder.Property(a => a.DataNascimento).IsRequired();
            builder.Property(a => a.Cpf).IsRequired().HasMaxLength(14);
            builder.Property(a => a.Rg).HasMaxLength(20);
            builder.Property(a => a.OrgaoExpedidor).HasMaxLength(20);
            builder.Property(a => a.Nacionalidade).HasMaxLength(50);
            builder.Property(a => a.Naturalidade).HasMaxLength(50);
            builder.Property(a => a.EstadoCivil).HasMaxLength(20);
            builder.Property(a => a.FiliacaoPaterna).HasMaxLength(100);
            builder.Property(a => a.FiliacaoMaterna).HasMaxLength(100);
            builder.Property(a => a.Profissao).HasMaxLength(50);
            builder.Property(a => a.JaParticipouCapacitacoes).IsRequired();
            builder.Property(a => a.QuaisCapacitacoes).HasMaxLength(255);
            builder.Property(a => a.DesejaReceberEmail).IsRequired();
            builder.Property(a => a.Status).IsRequired().HasConversion<string>().HasMaxLength(20);

            builder.HasOne(a => a.Sindicato)
                   .WithMany(s => s.Associados)
                   .HasForeignKey(a => a.SindicatoId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Endereco)
                   .WithMany()
                   .HasForeignKey(a => a.EnderecoId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(a => a.Propriedades)
                   .WithOne(p => p.Associado)
                   .HasForeignKey(p => p.AssociadoId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(a => a.Dependentes)
                   .WithOne(d => d.Associado)
                   .HasForeignKey(d => d.AssociadoId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(a => a.NumeroFiliacao).IsUnique();
            builder.HasIndex(a => a.Cpf).IsUnique();
            builder.HasIndex(a => a.Rg).IsUnique();
            builder.HasIndex(a => a.Nome);

        }
    }
}
