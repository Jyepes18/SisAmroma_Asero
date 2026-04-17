using Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace SisAmromaseoLimpieza.Controllers
{
    public class PDFController : Controller
    {
        private readonly IPdfService _pdfService;

        public PDFController(IPdfService pdfService)
        {
            _pdfService = pdfService;
        }

        [Authorize(Roles = "administrador")]
        [HttpGet]
        [Route("pdf/factura/{facturaId}")]
        public async Task<IActionResult> ObtenerFactura(int facturaId)
        {
            var resultado = await _pdfService.ObtenerFacura(facturaId);
            return File(resultado.Value.PDF, "application/pdf", resultado.Value.NombreCliente);
        }
    }
}
