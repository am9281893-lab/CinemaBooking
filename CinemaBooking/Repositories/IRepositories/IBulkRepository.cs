namespace CinemaBooking.Repositories.IRepositories;

public interface IBulkRepository<T> : IRepository<T> where T : class
{
    Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);
    void DeleteRange(IEnumerable<T> entities);
}
