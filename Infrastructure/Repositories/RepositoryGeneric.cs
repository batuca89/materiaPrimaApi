using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Infrastructure.Repositories
{
    public class RepositoryGeneric<T> : IRepositoryGeneric<T> where T : class
    {
        protected readonly ApplicationDbContext contex;

        public RepositoryGeneric(ApplicationDbContext contex)
        {
            this.contex = contex;
        }
     

        // --- MÉTODOS DE ESCRITURA (Sin cambios, no requieren Include) ---
        public async Task AddAsync(T entity) => await contex.Set<T>().AddAsync(entity);
        public void Update(T entity) => contex.Set<T>().Update(entity);
        public void Delete(T entity) => contex.Set<T>().Remove(entity);

        // --- MÉTODOS DE CONSULTA CON INCLUDES
            public async Task<IEnumerable<T>> GetAllAsync( Expression<Func<T, bool>>? filtro = null,
                Func<IQueryable<T>, IIncludableQueryable<T, object>>? includes = null)
              {
                IQueryable<T> query = contex.Set<T>();

                if (filtro != null) query = query.Where(filtro);

                if (includes != null) query = includes(query);

                return await query.ToListAsync();
            }

        public async Task<T?> GetByIdAsync(
            Expression<Func<T, bool>> filtro, 
            Func<IQueryable<T>, IIncludableQueryable<T, object>>? includes = null)
        {
            IQueryable<T> query = contex.Set<T>();

            if (includes != null) query = includes(query);

            return await query.FirstOrDefaultAsync(filtro);
        }


        public async Task<IEnumerable<T>> WhereAsync(
            Expression<Func<T, bool>> filtro,
            Func<IQueryable<T>, IIncludableQueryable<T, object>>? includes = null)
        {
            IQueryable<T> query = contex.Set<T>().Where(filtro);

            if (includes != null) query = includes(query);

            return await query.ToListAsync();
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> filtro) => await contex.Set<T>().AnyAsync(filtro);
    }
}