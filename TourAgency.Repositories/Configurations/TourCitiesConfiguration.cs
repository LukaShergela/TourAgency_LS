using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

internal class TourCitiesConfiguration : IEntityTypeConfiguration<TourCities>
{
    public void Configure(EntityTypeBuilder<TourCities> b)
    {
        b.HasKey(tc => tc.TourCityId);
        b.HasOne(tc => tc.Tour)
            .WithMany(t => t.TourCities)
            .HasForeignKey(tc => tc.TourId);
        b.HasOne(tc => tc.City)
            .WithMany(c => c.TourCities)
            .HasForeignKey(tc => tc.CityId);

        b.HasIndex(tc => new { tc.TourId, tc.CityId })
            .IsUnique();
    }
}
