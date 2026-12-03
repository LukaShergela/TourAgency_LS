using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

public class HotelServicesRepository : BaseRepository<HotelServices>, IHotelServicesRepository
{
    public HotelServicesRepository(TourAgencyDbContext context) : base(context)
    {

    }
}
