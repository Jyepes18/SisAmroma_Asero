using Interfaces;
using Microsoft.AspNetCore.Mvc;
using Models.Deudas;
using Services;

namespace SisAmromaseoLimpieza.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class DeudaController : ControllerBase
    {
        private readonly IDeudaService _deudaService;

        public DeudaController(IDeudaService deudaService)
        {
            _deudaService = deudaService;
        }

        [HttpPost]
        [Route("Crear-deuda-factura/{pedidoId}")]
        public async Task<IActionResult> CrearDeudaFactura(int pedidoId, [FromBody] CrearDeuda crearDeuda)
        {
            var result = await _deudaService.CrearDeudaFactura(pedidoId, crearDeuda);
            return Ok(result);
        }

        [HttpPost]
        [Route("obtener-deudas-pagina/{pagina}/cantidad/{cantidad}")]
        public async Task<IActionResult> UsuariosPaginado([FromRoute] int pagina, [FromRoute] int cantidad)
        {
            var result = await _deudaService.PaginarDeudas(pagina, cantidad);
            return Ok(result);
        }
    }
}
