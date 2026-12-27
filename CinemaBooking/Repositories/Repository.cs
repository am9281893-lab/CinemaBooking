using CinemaBooking.DataAccess;
using CinemaBooking.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace CinemaBooking.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly ApplicationDbContext _context; //= new();
    protected readonly DbSet<T> _dbSet;


    public Repository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }


    // CRUD

    public async Task CreateAsync(T entity, CancellationToken ct = default)
    {
        await _dbSet.AddAsync(entity);
    }


    public void Edit(T entity, CancellationToken ct = default)
    {
        _dbSet.Update(entity);
    }


    public void Delete(T entity, CancellationToken ct = default)
    {
        _dbSet.Remove(entity);

    }

    public async Task<int> CommitAsync(CancellationToken ct = default)
    {
        try
        {
            return await _context.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return 0;
        }

    }



    public IEnumerable<T> Get(Expression<Func<T, bool>>? expression,
        Expression<Func<T, object>>[]? includes = null,
         bool isTracked = true)
    {
        var entities = _dbSet.AsQueryable();

        // Add filter
        if (expression is not null)
            entities = entities.Where(expression);


        // Include
        if (includes is not null)
            foreach (var item in includes)
                entities = entities.Include(item);

        // Trackeing
        if (!isTracked)
            entities = entities.AsNoTracking();

        //entities = entities.Where(e => e.Status);


        return entities.AsEnumerable();
    }


    public T? GetOne(Expression<Func<T, bool>>? expression,
        Expression<Func<T, object>>[]? includes = null,
         bool isTracked = true)
    {
        return Get(expression, includes, isTracked).FirstOrDefault();
    }
}
