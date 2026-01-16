using Application.Dtos;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Materia_prima.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PuntoMuestreoController : ControllerBase
    {
        private readonly PuntoMuestreoService _puntoMuestreoService;

        public PuntoMuestreoController(PuntoMuestreoService puntoMuestreoService)
        {
            _puntoMuestreoService = puntoMuestreoService;
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CreatePuntoMuestreoDto dto)
        {
            var resultado = await _puntoMuestreoService.CrearPuntoMuestreoAsync(dto);
            return Ok(resultado);
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var puntos = await _puntoMuestreoService.getPuntoMuestreoAsync();
            return Ok(puntos);
        }
    }
}