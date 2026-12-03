using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

internal class TouristsConfiguration : IEntityTypeConfiguration<Tourists>
{
    public void Configure(EntityTypeBuilder<Tourists> b)
    {
        b.HasKey(t => t.TouristId);
        b.Property(t => t.TouristName)
            .IsRequired()
            .HasMaxLength(15);
        b.Property(t => t.TouristSurname)
            .IsRequired()
            .HasMaxLength(20);
        b.Property(t => t.PhoneNumber)
            .HasMaxLength(20);
        b.Property(bd => bd.BirthDate)
            .IsRequired()
            .HasColumnType("date");
        b.Property(tpn => tpn.TouristPersonalNumber)
            .IsRequired()
            .HasMaxLength(20);
        b.HasIndex(t => t.TouristPersonalNumber)
            .IsUnique();
        b.HasMany(t => t.TouristTours)
            .WithOne(tt => tt.Tourist)
            .HasForeignKey(tt => tt.TouristId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
