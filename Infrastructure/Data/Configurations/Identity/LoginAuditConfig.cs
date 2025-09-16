using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace Infrastructure.Data.Config
{
    public class LoginAuditConfig : IEntityTypeConfiguration<LoginAudit>
    {
        public void Configure(EntityTypeBuilder<LoginAudit> builder)
        {
            builder.ToTable("LoginAudit"); // Nome da tabela no banco de dados

            // Configuração da chave primária
            builder.HasKey(la => la.Id);

            // Configuração das propriedades
            builder.Property(la => la.UserId)
                .IsRequired()
                .HasMaxLength(450); // Tamanho adequado para IDs de usuário (Identity)

            builder.Property(la => la.Action)
                .IsRequired()
                .HasMaxLength(400);

            builder.Property(la => la.IpAddress)
                .HasMaxLength(45); // IPv6 pode ter até 45 caracteres

            builder.Property(la => la.Provider)
                .HasMaxLength(20);

            builder.Property(la => la.Success)
                .IsRequired();

            builder.Property(la => la.UserAgent)
                .HasMaxLength(200);

            builder.Property(la => la.Timestamp)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()"); // Usando função SQL para valor padrão

            // Configuração do relacionamento
            builder.HasOne(la => la.User)
                .WithMany()
                .HasForeignKey(la => la.UserId)
                .OnDelete(DeleteBehavior.Restrict); // Ou DeleteBehavior.Cascade dependendo da necessidade
        }
    }
}