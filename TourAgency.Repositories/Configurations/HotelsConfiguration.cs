using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

internal class HotelsConfiguration : IEntityTypeConfiguration<Hotels>
{
    public void Configure(EntityTypeBuilder<Hotels> b)
    {
        b.HasKey(h => h.HotelId);
        b.Property(h => h.HotelName)
            .IsRequired()
            .HasMaxLength(150);
        b.Property(s => s.Stars)
            .IsRequired();
        b.Property(ppn => ppn.PricePerNight)
            .IsRequired()
            .HasPrecision(10, 2);
        b.Property(ib => ib.IncludesBreakfast)
            .IsRequired();
        b.HasOne<City>()
            .WithMany(c => c.Hotels)
            .HasForeignKey(h => h.CityId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
