using Interfaces;
using Microsoft.AspNetCore.Mvc;
using Models.Deudas;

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
    }
}
