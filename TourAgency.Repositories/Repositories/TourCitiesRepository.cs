using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

public class TourCitiesRepository : BaseRepository<TourCities>, ITourCitiesRepository
{
    public TourCitiesRepository(TourAgencyDbContext context) : base(context)
    {

    }
}
