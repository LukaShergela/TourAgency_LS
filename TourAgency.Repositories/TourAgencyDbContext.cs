using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;

namespace TourAgency.Repositories;

public class TourAgencyDbContext : DbContext
{
    public DbSet<Tourists> Tourists { get; set; } = null!;
    public DbSet<Tours> Tours { get; set; } = null!;
    public DbSet<Hotels> Hotels { get; set; } = null!;
    public DbSet<HotelServices> HotelServices { get; set; } = null!;
    public DbSet<City> Cities { get; set; } = null!;
    public DbSet<Country> Countries { get; set; } = null!;
    public DbSet<TouristTours> TouristTours { get; set; } = null!;
    public DbSet<TourCities> TourCities { get; set; } = null!;
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost;Database=TourAgencyDb;Trusted_Connection=True;");
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TourAgencyDbContext).Assembly);
    }
}