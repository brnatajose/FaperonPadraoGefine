using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;

namespace Infrastructure.Data.Configurations
{
    public class RelatorioConfig : IEntityTypeConfiguration<Relatorio>
    {
        public void Configure(EntityTypeBuilder<Relatorio> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Nome)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(r => r.Descricao)
                .HasMaxLength(500);

            builder.Property(r => r.Colunas)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null))
                .HasColumnType("nvarchar(max)");

            builder.Property(r => r.Filtros)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => JsonSerializer.Deserialize<Dictionary<string, string>>(v, (JsonSerializerOptions)null))
                .HasColumnType("nvarchar(max)");

            builder.Property(r => r.OrdenarPor)
                .HasMaxLength(50);

            builder.Property(r => r.Formato)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(r => r.UsuarioCriacao)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(r => r.DataCriacao)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(r => r.DataAtualizacao)
                .IsRequired(false);

            builder.HasIndex(r => r.UsuarioCriacao)
                .HasDatabaseName("IX_Relatorios_UsuarioCriacao");

            builder.HasIndex(r => r.DataCriacao)
                .HasDatabaseName("IX_Relatorios_DataCriacao");

            builder.ToTable("Relatorios", "relatorios");
        }
    }
}