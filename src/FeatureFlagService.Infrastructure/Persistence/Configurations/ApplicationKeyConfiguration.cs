using FeatureFlagService.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FeatureFlagService.Infrastructure.Persistence.Configurations;

public sealed class ApplicationKeyConfiguration : IEntityTypeConfiguration<ApplicationKey>
{
    public void Configure(EntityTypeBuilder<ApplicationKey> builder)
    {
        builder.HasKey(key => key.Id);

        builder.Property(key => key.HashedKey)
               .IsRequired()
               .HasMaxLength(64);

        builder.HasIndex(key => key.HashedKey)
               .IsUnique();

        builder.Property(key => key.CreatedAt)
               .IsRequired();
    }
}
