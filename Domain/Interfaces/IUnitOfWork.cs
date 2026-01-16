
namespace Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepositoryPuntoMuestreo PuntoMuestreo { get; }
        IRepositoryAnalisis Analisis { get; }
        Task<int> SaveAsync();
    }
}
