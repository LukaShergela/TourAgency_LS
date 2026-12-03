using Microsoft.EntityFrameworkCore.Storage;
using TourAgency.Repositories.Interfaces;
using TourAgency.Repositories.Repositories;

namespace TourAgency.Repositories.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly TourAgencyDbContext _context;
    public ICityRepository CityRepository { get; }
    public ICountryRepository CountryRepository { get; }
    public IHotelsRepository HotelsRepository { get; }
    public IHotelServicesRepository HotelServicesRepository { get; }
    public ITourCitiesRepository TourCitiesRepository { get; }
    public ITouristToursRepository TouristToursRepository { get; }
    public ITouristRepository TouristRepository { get; }
    public IToursRepository ToursRepository { get; }
    public UnitOfWork(TourAgencyDbContext context)
    {
        _context = context;
        CityRepository = new CityRepository(_context);
        CountryRepository = new CountryRepository(_context);
        HotelsRepository = new HotelsRepository(_context);
        HotelServicesRepository = new HotelServicesRepository(_context);
        TourCitiesRepository = new TourCitiesRepository(_context);
        TouristToursRepository = new TouristToursRepository(_context);
        TouristRepository = new TouristRepository(_context);
        ToursRepository = new ToursRepository(_context);
    }
    public int SaveChanges()
    {
        return _context.SaveChanges();
    }
    private IDbContextTransaction? _transaction;
    public void BeginTransaction()
    {
        if(_transaction != null)
            throw new InvalidOperationException("Transaction already started.");


        _transaction = _context.Database.BeginTransaction();
    }
    public void Commit()
    {
        _transaction?.Commit();
        _transaction?.Dispose();
        _transaction = null;
    }

    public void Rollback()
    {
        _transaction?.Rollback();
        _transaction?.Dispose();
        _transaction = null;
    }
    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
