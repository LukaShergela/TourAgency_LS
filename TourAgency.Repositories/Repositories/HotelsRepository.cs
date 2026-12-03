using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

public class HotelsRepository : BaseRepository<Hotels>, IHotelsRepository
{
    public HotelsRepository(TourAgencyDbContext context) : base(context)
    {

    }
}
