

using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Domain.Interfaces
{
    public interface IRepositoryGeneric<T> where T : class
    {
        Task AddAsync(T entity);
        Task<bool> AnyAsync(Expression<Func<T, bool>> filtro);
        void Delete(T entity);
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? filtro = null, Func<IQueryable<T>, IIncludableQueryable<T, object>>? includes = null);
        Task<T?> GetByIdAsync(Expression<Func<T, bool>> filtro, Func<IQueryable<T>, IIncludableQueryable<T, object>>? includes = null);
        void Update(T entity);
        Task<IEnumerable<T>> WhereAsync(Expression<Func<T, bool>> filtro, Func<IQueryable<T>, IIncludableQueryable<T, object>>? includes = null);
    }
}
