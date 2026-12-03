using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

internal class HotelServicesConfiguration : IEntityTypeConfiguration<HotelServices>
{
    public void Configure(EntityTypeBuilder<HotelServices> b)
    {
        b.HasKey(hs => hs.HotelServiceId);
        b.Property(hs => hs.ServiceName)
            .IsRequired()
            .HasMaxLength(100);
        b.Property(hs => hs.Description)
            .HasMaxLength(500);
        b.Property(hs => hs.Price)
            .IsRequired()
            .HasPrecision(10, 2);
        b.HasMany(h => h.Hotels)
            .WithMany(hs => hs.HotelServices);
    }
}