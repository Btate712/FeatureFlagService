using FeatureFlagService.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FeatureFlagService.Infrastructure.Persistence.Configurations;

public sealed class FeatureFlagConfiguration : IEntityTypeConfiguration<FeatureFlag>
{
    public void Configure(EntityTypeBuilder<FeatureFlag> builder)
    {
        builder.HasKey(f => f.Id);

        builder.Property(f => f.Name)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(f => f.CreatedAt)
               .IsRequired();
    }
}
