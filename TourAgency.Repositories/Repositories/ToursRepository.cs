using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

public class ToursRepository : BaseRepository<Tours>, IToursRepository
{
    public ToursRepository(TourAgencyDbContext context) : base(context)
    {

    }
}
