using Domain.Interfaces;
using Infrastructure.Repositories;

namespace Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext contex;
        private IRepositoryPuntoMuestreo repositoryPuntoMuestreo;
        private IRepositoryAnalisis repositoryAnalisis;


        public UnitOfWork(ApplicationDbContext contex)
        {
            this.contex = contex;
        }

        public IRepositoryPuntoMuestreo PuntoMuestreo => repositoryPuntoMuestreo ??= new RepositoryPuntoMuestreo(contex);          
        public IRepositoryAnalisis Analisis => repositoryAnalisis ??= new RepositoryAnalisis(contex);
        public async Task<int> SaveAsync()
        {
            return await contex.SaveChangesAsync();
        }
        public void Dispose()
        {
            contex.Dispose();
        }
    }
}
