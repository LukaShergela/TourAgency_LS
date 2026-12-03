using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

internal class ToursConfiguration : IEntityTypeConfiguration<Tours>
{
    public void Configure(EntityTypeBuilder<Tours> b)
    {
        b.HasKey(t => t.TourId);
        b.Property(t => t.TourName)
            .IsRequired()
            .HasMaxLength(150);
        b.Property(t => t.Description)
            .IsRequired()
            .HasMaxLength(1000);
        b.Property(t => t.TourPrice)
            .IsRequired()
            .HasPrecision(10, 2);
        b.Property(t => t.TourDuration)
            .IsRequired();
        b.Property(tc => tc.TourCode)
            .IsRequired()
            .HasMaxLength(50);
        b.HasIndex(t => t.TourCode)
            .IsUnique();
    }
}