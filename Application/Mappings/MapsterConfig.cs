using Application.Dtos;
using Domain.Entities;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mappings
{
    public class MapsterConfig
    {
        public static void RegisterMappings()
        {
            TypeAdapterConfig<CreateRegistroAnalisisDto, Analisis>
                .NewConfig()
                .Ignore(dest => dest.id)
                // Ignoramos el objeto de navegación para que EF use solo la FK
                .Ignore(dest => dest.PuntoMuestreo)
                .Map(dest => dest.fecha_carga, src => DateTime.UtcNow)
                .Map(dest => dest.activo, src => true);
        }
    }
}
