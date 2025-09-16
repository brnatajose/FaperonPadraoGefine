// Infrastructure/Data/Configurations/LoginAttemptConfiguration.cs
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

public class LoginAttemptConfiguration : IEntityTypeConfiguration<LoginAttempt>
{
    public void Configure(EntityTypeBuilder<LoginAttempt> builder)
    {
        builder.Property(a => a.IpAddress).HasMaxLength(45).IsRequired();
        builder.HasIndex(a => a.IpAddress);
        builder.HasIndex(a => a.AttemptTime);
    }
}