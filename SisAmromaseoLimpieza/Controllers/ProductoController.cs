using Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.Productos;

namespace SisAmromaseoLimpieza.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly IProductoService _productoService;

        public ProductoController(IProductoService productoService)
        {
            _productoService = productoService;
        }

        [Authorize(Roles = "administrador")]
        [HttpPost("crear")]
        public async Task<IActionResult> CrearProducto([FromBody] CUProducto producto)
        {
            var result = await _productoService.CrearProducto(producto);
            return Ok(result);
        }

        [Authorize(Roles = "administrador")]
        [HttpPost("actualiza-id/{productoId}")]
        public async Task<IActionResult> ActualizarProducto([FromRoute] int productoId, [FromBody] CUProducto producto)
        {
            var result = await _productoService.ActualizarProducto(productoId, producto);
            return Ok(result);
        }

        [Authorize(Roles = "administrador")]
        [HttpGet("obtener-id/{productoId}")]
        public async Task<IActionResult> ObtenerProducto([FromRoute] int productoId)
        {
            var result = await _productoService.ObtenerProducto(productoId);
            return Ok(result);
        }

        [Authorize(Roles = "administrador")]
        [HttpGet("obtener-productos")]
        public async Task<IActionResult> ObtenerProductos()
        {
            var result = await _productoService.ObtenerProductos();
            return Ok(result);
        }

        [Authorize(Roles = "administrador")]
        [HttpPost("obtener-productos-pagina/{pagina}/cantidad/{cantidad}")]
        public async Task<IActionResult> UsuariosPaginado([FromRoute] int pagina, [FromRoute] int cantidad)
        {
            var result = await _productoService.ObtenerProductosPaginados(pagina, cantidad);
            return Ok(result);
        }
    }
}