using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

public class TouristRepository : BaseRepository<Tourists>, ITouristRepository
{
    public TouristRepository(TourAgencyDbContext context) : base(context)
    {

    }
}