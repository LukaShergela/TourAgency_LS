using TourAgency.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace TourAgency.Repositories.Repositories;

public class BaseRepository<T> : IBaseRepository<T>
    where T : class
{
    protected readonly TourAgencyDbContext _context;

    public BaseRepository(TourAgencyDbContext context)
    {
        _context = context;
    }
    protected DbSet<T> Entities => _context.Set<T>();
    public void Add(T entity)
    {
        Entities.Add(entity);
    }
    public void Update(T entity)
    {
        Entities.Update(entity);
    }
    public void Delete(T entity)
    {
        Entities.Remove(entity);
    }
    public T? GetById(int id)
    {
        return Entities.Find(id);
    }
    public IEnumerable<T> GetAll()
    {
        return Entities.ToList();
    }
}
