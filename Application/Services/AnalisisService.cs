using Application.Dtos;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class AnalisisService
    {
        private readonly IUnitOfWork uow;

        public AnalisisService(IUnitOfWork uow)
        {
            this.uow = uow;
        }

        public async Task<IEnumerable<Analisis>> getAnalisisAsync()
        {
            var analisis = await uow.Analisis.GetAllAsync(includes: p => p.Include(a => a.PuntoMuestreo));
            return analisis;
        }
        public async Task<Analisis> createAnalisis(CreateRegistroAnalisisDto createRegistroAnalisisDto) 
        {
            var PuntoMuestreoExistente = await uow.PuntoMuestreo.AnyAsync(p => p.cod_punto_muestreo.Equals(createRegistroAnalisisDto.cod_punto_muestreo));
            if (!PuntoMuestreoExistente)
            {
                throw new NotFoundException("El punto de muestreo no existe.");
            }
            var nuevoAnalisis = createRegistroAnalisisDto.Adapt<Analisis>();

            //ValidateLemonQuantity(nuevoAnalisis);

            await uow.Analisis.AddAsync(nuevoAnalisis);

            await uow.SaveAsync();

            return nuevoAnalisis;
        }

        public async Task<bool> AnalisisExists(int cod_analisis)
        {
            return await uow.Analisis.AnyAsync(a => a.cod_analisis == cod_analisis);
        }

        public async Task<Analisis> updateAnalisis(int cod_analisis, UpdateAnalisisDto updateAnalisisDto)
        {
            var analisisExistente = (await uow.Analisis.WhereAsync(a => a.cod_analisis == cod_analisis))
                                    .FirstOrDefault();

            if (analisisExistente == null)
            {
                throw new NotFoundException($"El analisis con codigo {cod_analisis} no fue encontrado");
            }

            updateAnalisisDto.Adapt(analisisExistente);

            ////ValidateLemonQuantity(analisisExistente);

            uow.Analisis.Update(analisisExistente); 
            await uow.SaveAsync();

            return analisisExistente;
        }

  

        public async Task<List<object>> getInforme()
        {
            var analisis = await uow.Analisis.WhereAsync(p => p.activo.Equals(true));

            List<object> informe = new List<object>();

            foreach (var item in analisis)
            {
                var data = new
                {
                  cod_analis =  item.cod_analisis,
                    fecha_analisis = item.fecha,
                    item.cod_proveedor,
                    item.cod_finca,
                    item.cod_variedad,
                    item.usuario,
                    item.clasificacion,
                    item.hora_muestro,
                    item.cod_punto_muestreo,
                    item.dt_toneledas,
                    item.dt_ticket,
                    item.s_peso_muestra,
                    item.s_normalidad_br,
                    item.s_ml_gastados,
                    item.g_cantidad_limones,
                    item.j_normalidad_naoh,
                    item.j_bx,
                    item.j_peso_muestra,
                    item.j_vol_gastado,
                    item.rj_peso_fruta,
                    item.rj_peso_jugo_pulpa,
                    item.rj_peso_jugo_filtrado,
                    item.t_cantidad_limones_total,
                    item.t_cantidad_limones_chico,
                    item.t_cantidad_limones_mediano,
                    item.t_cantidad_limones_grande,
                    item.c_cantidad_limones_manchado,
                    item.c_cantidad_limones_blando,
                    item.c_cantidad_limones_podrido,
                    item.c_cantidad_limones_anomalo,
                    item.c_cantidad_limones_ok,
                    item.c_promedio_espesor_cascara,
                    item.c_color,
                    item.c_silo,
                    item.is_molida_dia,
                    item.c_observaciones
                };

                informe.Add(data);
            }
            return informe;
        }
    }
}
