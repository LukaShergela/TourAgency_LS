namespace TourAgency.Repositories.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ICityRepository CityRepository { get; }
    ICountryRepository CountryRepository { get; }
    IHotelServicesRepository HotelServicesRepository { get; }
    IHotelsRepository HotelsRepository { get; }
    ITourCitiesRepository TourCitiesRepository { get; }
    ITouristRepository TouristRepository { get; }
    ITouristToursRepository TouristToursRepository { get; }
    IToursRepository ToursRepository { get; }

    int SaveChanges();

    void BeginTransaction();
    void Commit();
    void Rollback();
}