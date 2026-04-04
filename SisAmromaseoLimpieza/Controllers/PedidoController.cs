using Interfaces;
using Microsoft.AspNetCore.Mvc;
using Models.Pedidos;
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

        [HttpPost]
        [Route("crear")]
        public async Task<IActionResult> CrearPedido([FromBody] RU_Pedido crearPedido)
        {
            var result = await _pedidoService.CrearPedido(crearPedido);
            return Ok(result);
        }

        [HttpPost]
        [Route("actualizar-id/{pedidoId}")]
        public async Task<IActionResult> CrearPedido([FromRoute] int pedidoId, [FromBody] RU_Pedido crearPedido)
        {
            var result = await _pedidoService.ActualizarPedido(pedidoId, crearPedido);
            return Ok(result);
        }

        [HttpGet]
        [Route("obtener-id/{pedidoId}")]
        public async Task<IActionResult> CrearPedido([FromRoute] int pedidoId)
        {
            var result = await _pedidoService.ObtenerPedido(pedidoId);
            return Ok(result);
        }


        [HttpPost]
        [Route("obtener-pedidos-pagina/{pagina}/cantidad/{cantidad}")]
        public async Task<IActionResult> UsuariosPaginado([FromRoute] int pagina, [FromRoute] int cantidad)
        {
            var result = await _pedidoService.ObtenerPedidosPaginados(pagina, cantidad);
            return Ok(result);
        }
    }
}
