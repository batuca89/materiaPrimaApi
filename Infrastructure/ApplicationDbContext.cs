
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Listado maestro de secuencias del sistema
        var secuencias = new[]
        {
        "SecuenciaCodPuntoMuestro",
        "SecuenciaCodAnalisis",
    };

        foreach (var nombre in secuencias)
        {
            modelBuilder.HasSequence<int>(nombre)
                .StartsAt(1)
                .IncrementsBy(1);
        }

        modelBuilder.ApplyConfigurationsFromAssembly(System.Reflection.Assembly.GetExecutingAssembly());
    }

    public DbSet<Analisis> registro_analisis { get; set; }
    public DbSet<PuntoMuestro> punto_muestro { get; set; }
}