using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class PuntoMuestroConfiguration : IEntityTypeConfiguration<PuntoMuestro>
    {
        public void Configure(EntityTypeBuilder<PuntoMuestro> builder)
        {
            builder.ToTable("punto_muestro");

            // Definimos la Primary Key
            builder.HasKey(p => p.id);
            builder.Property(p => p.id).UseIdentityColumn();

            // Usamos la secuencia que definiste en el DbContext para el código de negocio
            builder.Property(p => p.cod_punto_muestreo)
                   .HasDefaultValueSql("NEXT VALUE FOR SecuenciaCodPuntoMuestro");

            builder.Property(p => p.activo).HasDefaultValue(true);
            builder.Property(prop => prop.fecha_carga).HasDefaultValueSql("GETDATE()");
        }
    }
}