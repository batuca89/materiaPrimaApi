using Domain.Interfaces;
using Mapster;
using Domain.Entities;
using Application.Dtos;
using Domain.Exceptions;


namespace Application.Services
{
    public class PuntoMuestreoService
    {
        private readonly IUnitOfWork uow;

        public PuntoMuestreoService( IUnitOfWork uow)
        {
            this.uow = uow;
        }

        public async Task<List<PuntoMuestro>> getPuntoMuestreoAsync() 
        { 
            List<PuntoMuestro> puntosMuestreo = (await uow.PuntoMuestreo.GetAllAsync()).OrderBy(p => p.nombre).ToList();
            return puntosMuestreo;
        }
        public async Task<PuntoMuestro> CrearPuntoMuestreoAsync(CreatePuntoMuestreoDto dto)
        {
            //Verificar si ya existe un punto de muestreo con el mismo nombre
            bool existeNombre = await uow.PuntoMuestreo.AnyAsync(p => p.nombre.Equals(dto.nombre));
            if (existeNombre)
            {
                throw new NombreDuplicadoException($"Ya existe un punto de muestreo con el nombre {dto.nombre}");
            }
            //Crear la entidad PuntoMuestro
            var newPuntoMuestro = dto.Adapt<PuntoMuestro>();       
            newPuntoMuestro.nombre = dto.nombre.ToUpper();

            //Agregar la nueva entidad al repositorio
            await uow.PuntoMuestreo.AddAsync(newPuntoMuestro);
            //Guardar los cambios en la base de datos
            await uow.SaveAsync();
            return newPuntoMuestro;
        }

    }
}
