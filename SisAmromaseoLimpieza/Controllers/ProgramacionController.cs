using Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.Pedidos;
using Services;

namespace SisAmromaseoLimpieza.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProgramacionController : ControllerBase
    {
        private readonly IProgramacionService _programacionService;

        public ProgramacionController(IProgramacionService programacionService)
        {
            _programacionService = programacionService;
        }

        [Authorize(Roles = "administrador")]
        [HttpPost]
        [Route("crear")]
        public async Task<IActionResult> CrearProgramacion([FromBody] RU_Programacion crearProgramacion)
        {
            var result = await _programacionService.CrearProgramacion(crearProgramacion);
            return Ok(result);
        }

        [Authorize(Roles = "administrador")]
        [HttpPost]
        [Route("actualizar-id/{pedidoId}")]
        public async Task<IActionResult> ActualizarProgramacion([FromRoute] int pedidoId, [FromBody] RU_Programacion crearProgramacion)
        {
            var result = await _programacionService.ActualizarProgramacion(pedidoId, crearProgramacion);
            return Ok(result);
        }

        [Authorize(Roles = "administrador")]
        [HttpGet]
        [Route("obtener-id/{pedidoId}")]
        public async Task<IActionResult> CrearProgramacion([FromRoute] int pedidoId)
        {
            var result = await _programacionService.ObtenerProgramacion(pedidoId);
            return Ok(result);
        }

        [Authorize(Roles = "administrador")]
        [HttpPost]
        [Route("obtener-pedidos-pagina/{pagina}/cantidad/{cantidad}")]
        public async Task<IActionResult> ProgramacionPaginado([FromRoute] int pagina, [FromRoute] int cantidad, [FromBody] ProgramacionFilter programacionFilter)
        {
            var result = await _programacionService.ObtenerProgramacionPaginados(pagina, cantidad, programacionFilter);
            return Ok(result);
        }
    }
}
