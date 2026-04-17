using Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.Productos;
using Services;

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
        [HttpPost]
        [Route("crear")]
        public async Task<IActionResult> CrearProducto([FromBody] CUProducto producto)
        {
            var result = await _productoService.CrearProducto(producto);
            return Ok(result);
        }

        [Authorize(Roles = "administrador")]
        [HttpPost]
        [Route("actualiza-id/{productoId}")]
        public async Task<IActionResult> ActualizarProducto([FromRoute] int productoId, [FromBody] CUProducto producto)
        {
            var result = await _productoService.ActualizarProducto(productoId, producto);
            return Ok(result);
        }

        [Authorize(Roles = "administrador")]
        [HttpGet]
        [Route("obtener-id/{productoId}")]
        public async Task<IActionResult> ObtenerProducto([FromRoute] int productoId)
        {
            var result = await _productoService.ObtenerProducto(productoId);
            return Ok(result);
        }

        [Authorize(Roles = "administrador")]
        [HttpGet]
        [Route("obtener-productos")]
        public async Task<IActionResult> ObtenerProductos()
        {
            var result = await _productoService.ObtenerProductos();
            return Ok(result);
        }

        [Authorize(Roles = "administrador")]
        [HttpPost]
        [Route("obtener-productos-pagina/{pagina}/cantidad/{cantidad}")]
        public async Task<IActionResult> UsuariosPaginado([FromRoute] int pagina, [FromRoute] int cantidad)
        {
            var result = await _productoService.ObtenerProductosPaginados(pagina, cantidad);
            return Ok(result);
        }
    }
}
