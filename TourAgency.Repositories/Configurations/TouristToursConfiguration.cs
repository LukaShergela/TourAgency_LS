using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

internal class TouristToursConfiguration : IEntityTypeConfiguration<TouristTours>
{
    public void Configure(EntityTypeBuilder<TouristTours> b)
    {
        b.HasKey(tt => tt.TouristTourId);
        b.Property(d => d.DepartureDate)
            .IsRequired()
            .HasColumnType("date");
        b.Property(r => r.ArrivalDate)
            .IsRequired()
            .HasColumnType("date");
        b.HasOne(tt => tt.Tourist)
            .WithMany(t => t.TouristTours)
            .HasForeignKey(tt => tt.TouristId);
        b.HasOne(tt => tt.Tour)
            .WithMany(t => t.TouristTours)
            .HasForeignKey(tt => tt.TourId);
    }
}
