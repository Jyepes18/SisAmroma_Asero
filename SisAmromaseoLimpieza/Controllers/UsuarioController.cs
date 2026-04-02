using Interfaces;
using Microsoft.AspNetCore.Mvc;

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

        [HttpGet]
        [Route("obtener-usuario-id/{usuarioId}")]
        public async Task<IActionResult> ObtenerUsuario([FromRoute] int usuarioId)
        {
            var result = await _usuarioService.ObtenerUsuarioId(usuarioId);
            return Ok(result);
        }
    }
}
