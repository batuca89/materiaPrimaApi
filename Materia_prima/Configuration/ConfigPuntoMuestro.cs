using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration
{
    public class ConfigPuntoMuestro : IEntityTypeConfiguration<PuntoMuestro>
    {
        public void Configure(EntityTypeBuilder<PuntoMuestro> builder)
        {
            builder.HasKey(p => p.id);

            // ID sigue siendo el autoincremental de sistema
            builder.Property(p => p.id)
                .ValueGeneratedOnAdd();

            // ESTÁNDAR: cod_punto_muestro usa la secuencia definida en el DbContext
            builder.Property(p => p.cod_punto_muestreo)
                .HasDefaultValueSql("NEXT VALUE FOR SecuenciaCodPuntoMuestro");

            builder.HasIndex(p => p.cod_punto_muestreo)
                .IsUnique();

            builder.Property(prop => prop.nombre).IsRequired();
            builder.Property(prop => prop.activo).HasDefaultValue(true);
            builder.Property(prop => prop.fecha_carga).HasDefaultValueSql("GETDATE()");
        }
    }
}