using CinemaBooking.DataAccess;
using CinemaBooking.Repositories.IRepositories;

namespace CinemaBooking.Repositories;

public class BulkRepository<T> : Repository<T>, IBulkRepository<T> where T : class
{
    private readonly ApplicationDbContext _context;

    public BulkRepository(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
    {
        await _context.Set<T>().AddRangeAsync(entities, cancellationToken);
    }

    public void DeleteRange(IEnumerable<T> entities)
    {
        _context.Set<T>().RemoveRange(entities);
    }
}
