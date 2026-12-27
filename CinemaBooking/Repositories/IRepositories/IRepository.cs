using System.Linq.Expressions;

namespace CinemaBooking.Repositories.IRepositories;

public interface IRepository<T> where T : class
{
    Task CreateAsync(T entity, CancellationToken ct = default);


    void Edit(T entity, CancellationToken ct = default);


    void Delete(T entity, CancellationToken ct = default);

    Task<int> CommitAsync(CancellationToken ct = default);



    IEnumerable<T> Get(Expression<Func<T, bool>>? expression,
        Expression<Func<T, object>>[]? includes = null,
         bool isTracked = true);


    T? GetOne(Expression<Func<T, bool>>? expression,
       Expression<Func<T, object>>[]? includes = null,
        bool isTracked = true);
}

