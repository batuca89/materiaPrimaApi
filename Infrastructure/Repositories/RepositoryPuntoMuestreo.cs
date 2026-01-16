using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Infrastructure.Repositories
{
    public class RepositoryPuntoMuestreo : RepositoryGeneric<PuntoMuestro>, IRepositoryPuntoMuestreo
    {
        public RepositoryPuntoMuestreo(ApplicationDbContext contex) : base(contex)
        {
            
        }

    }
}