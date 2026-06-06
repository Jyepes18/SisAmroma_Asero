using Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.Deudas;
using Services;

namespace SisAmromaseoLimpieza.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class PedidoController : ControllerBase
    {
        private readonly IPedidoService _pedidoService;

        public PedidoController(IPedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        [Authorize(Roles = "administrador")]
        [HttpPost]
        [Route("Crear-deuda-factura/{pedidoId}")]
        public async Task<IActionResult> CrearDeudaFactura(int pedidoId, [FromBody] CrearPedido crearPedido)
        {
            var result = await _pedidoService.CrearPedido(pedidoId, crearPedido);
            return Ok(result);
        }

        [Authorize(Roles = "administrador")]
        [HttpPost]
        [Route("obtener-deudas-pagina/{pagina}/cantidad/{cantidad}")]
        public async Task<IActionResult> UsuariosPaginado([FromRoute] int pagina, [FromRoute] int cantidad)
        {
            var result = await _pedidoService.PaginarPedido(pagina, cantidad);
            return Ok(result);
        }
    }
}
