using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration
{
    public class ConfigRegistroAnalisis : IEntityTypeConfiguration<Analisis>
    {
        public void Configure(EntityTypeBuilder<Analisis> builder)
        {
            builder.HasKey(p => p.id);

            builder.Property(p => p.id)
                .ValueGeneratedOnAdd();

            builder.Property(p => p.cod_analisis).
                HasDefaultValueSql("NEXT VALUE FOR SecuenciaCodAnalisis")
                .IsRequired();

            builder.HasIndex(p => p.cod_analisis)
                .IsUnique();

            //RELACIÓN con PuntoMuestro usando cod_punto_muestro
            builder.HasOne(p => p.PuntoMuestreo)
                .WithMany()
                .HasForeignKey(p => p.cod_punto_muestreo)
                .HasPrincipalKey(pm => pm.cod_punto_muestreo)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.Property(prop => prop.fecha).IsRequired();
            builder.Property(prop => prop.cod_proveedor).IsRequired();
            builder.Property(prop => prop.cod_finca).IsRequired();
            builder.Property(prop => prop.cod_variedad).IsRequired();
            builder.Property(prop => prop.usuario).IsRequired();
            builder.Property(prop => prop.clasificacion).IsRequired();
            builder.Property(prop => prop.hora_muestro).IsRequired();
            builder.Property(prop => prop.cod_punto_muestreo).IsRequired();
            builder.Property(prop => prop.dt_toneledas).IsRequired();
            builder.Property(prop => prop.dt_ticket).IsRequired();
            builder.Property(prop => prop.s_peso_muestra).IsRequired();
            builder.Property(prop => prop.s_normalidad_br).IsRequired();
            builder.Property(prop => prop.s_ml_gastados).IsRequired();
            builder.Property(prop => prop.g_peso_muestra).IsRequired();
            builder.Property(prop => prop.g_cantidad_limones).IsRequired();
            builder.Property(prop => prop.j_normalidad_naoh).IsRequired();
            builder.Property(prop => prop.j_bx).IsRequired();
            builder.Property(prop => prop.j_peso_muestra).IsRequired();
            builder.Property(prop => prop.j_vol_gastado).IsRequired();
            builder.Property(prop => prop.rj_peso_fruta).IsRequired();
            builder.Property(prop => prop.rj_peso_jugo_pulpa).IsRequired();
            builder.Property(prop => prop.rj_peso_jugo_filtrado).IsRequired();
            builder.Property(prop => prop.t_cantidad_limones_total).IsRequired();
            builder.Property(prop => prop.t_cantidad_limones_chico).IsRequired();
            builder.Property(prop => prop.t_cantidad_limones_mediano).IsRequired();
            builder.Property(prop => prop.t_cantidad_limones_grande).IsRequired();
            builder.Property(prop => prop.c_cantidad_limones_manchado).IsRequired();
            builder.Property(prop => prop.c_cantidad_limones_blando).IsRequired();
            builder.Property(prop => prop.c_cantidad_limones_podrido).IsRequired();
            builder.Property(prop => prop.c_cantidad_limones_anomalo).IsRequired();
            builder.Property(prop => prop.c_cantidad_limones_ok).IsRequired();
            builder.Property(prop => prop.c_promedio_espesor_cascara).IsRequired();
            builder.Property(prop => prop.c_color).IsRequired();
            builder.Property(prop => prop.c_silo).IsRequired();
            builder.Property(prop => prop.is_molida_dia).IsRequired();
            builder.Property(prop => prop.fecha_carga).HasDefaultValueSql("GETDATE()");

            // para cada propiedad decimal, establecer precision y escala

            foreach (var property in builder.Metadata.GetProperties()
                .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                // SQL Server: decimal(18,2)
                property.SetPrecision(18);
                property.SetScale(2);
            }
        }
    }
}