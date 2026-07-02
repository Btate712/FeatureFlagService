using FeatureFlagService.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FeatureFlagService.Infrastructure.Persistence.Configurations;

public sealed class ApplicationConfiguration : IEntityTypeConfiguration<Application>
{
    public void Configure(EntityTypeBuilder<Application> builder)
    {
        builder.HasKey(application => application.Id);

        builder.Property(application => application.Name)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(application => application.CreatedAt)
               .IsRequired();

        builder.HasOne(application => application.Key)
               .WithOne()
               .HasForeignKey<ApplicationKey>(key => key.ApplicationId);
    }
}
