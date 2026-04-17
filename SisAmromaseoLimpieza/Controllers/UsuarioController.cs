using Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.Usuarios;

namespace SisAmromaseoLimpieza.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [Authorize(Roles = "administrador")]
        [HttpGet]
        [Route("obtener-usuarios")]
        public async Task<IActionResult> ObtenerUsuarios()
        {
            var result = await _usuarioService.ObtenerUsuarios();
            return Ok(result);
        }

        [Authorize(Roles = "administrador")]
        [HttpGet]
        [Route("obtener-usuario-id/{usuarioId}")]
        public async Task<IActionResult> ObtenerUsuario([FromRoute] int usuarioId)
        {
            var result = await _usuarioService.ObtenerUsuarioId(usuarioId);
            return Ok(result);
        }

        [Authorize(Roles = "administrador")]
        [HttpPost]
        [Route("crear-usuario")]
        public async Task<IActionResult> CrearUsuario([FromBody] RU_Usuario creaUsuario)
        {
            var result = await _usuarioService.CrearUsuario(creaUsuario);
            return Ok(result);
        }

        [Authorize(Roles = "administrador")]
        [HttpPost]
        [Route("actualizar-usuario-id/{usuarioId}")]
        public async Task<IActionResult> ActualizarUsuario([FromRoute] int usuarioId, [FromBody] RU_Usuario actualizarUsuario)
        {
            var result = await _usuarioService.ActualizarUsuario(usuarioId, actualizarUsuario);
            return Ok(result);
        }

        [Authorize(Roles = "administrador")]
        [HttpPost]
        [Route("obtener-usuarios-pagina/{pagina}/cantidad/{cantidad}")]
        public async Task<IActionResult> UsuariosPaginado([FromRoute] int pagina, [FromRoute] int cantidad)
        {
            var result = await _usuarioService.ObtenerUsuariosPaginados(pagina, cantidad);
            return Ok(result);
        }
    }
}
