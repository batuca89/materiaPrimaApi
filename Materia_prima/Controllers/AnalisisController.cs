using Application.Dtos;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Materia_prima.Controllers
{
    [ApiController]
    [Route("api/analisis")]
    public class AnalisisController : ControllerBase
    {
        private readonly AnalisisService analisisService;

        public AnalisisController(AnalisisService analisisService)
        {
            this.analisisService = analisisService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAnalisis()
        {
            var resultado = await analisisService.getAnalisisAsync();
            return Ok(resultado);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAnalisis(CreateRegistroAnalisisDto dto)
        {
            var resultado = await analisisService.createAnalisis(dto);
            return Ok(resultado);
        }

        [HttpPut("{cod_analisis}")]
        public async Task<IActionResult> UpdateAnalisis(int cod_analisis, UpdateAnalisisDto dto)
        {
            var resultado = await analisisService.updateAnalisis(cod_analisis, dto);
            return Ok(resultado);
        }
    }
}
