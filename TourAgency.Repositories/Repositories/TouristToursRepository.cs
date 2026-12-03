using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

public class TouristToursRepository : BaseRepository<TouristTours>, ITouristToursRepository
{
    public TouristToursRepository(TourAgencyDbContext context) : base(context)
    {

    }
}
