using System.Linq.Expressions;

namespace ExploreBangladesh360.DAL.Interfaces;

public interface IGenericRepository<T> where T : class
{
    IQueryable<T> Query();

    Task<List<T>> GetAllAsync();

    Task<T?> GetByIdAsync(int id);

    Task<List<T>> FindAsync(
        Expression<Func<T, bool>> predicate);

    Task<bool> ExistsAsync(
        Expression<Func<T, bool>> predicate);

    Task AddAsync(T entity);

    void Update(T entity);

    void Delete(T entity);

    Task<int> SaveChangesAsync();
}