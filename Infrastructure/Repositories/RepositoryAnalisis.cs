using Domain.Entities;
using Domain.Interfaces;
using Microsoft.Identity.Client;

namespace Infrastructure.Repositories
{
    public class RepositoryAnalisis : RepositoryGeneric<Analisis>, IRepositoryAnalisis
    {
        public RepositoryAnalisis(ApplicationDbContext contex) : base(contex)
        {
            
        }
        
    }
}
