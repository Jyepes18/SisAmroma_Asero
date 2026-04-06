using Models;
using Models.Facturas;

namespace Interfaces
{
    public interface IPdfService
    {
        Task<Result<byte[], int>> GenerarPdfPedidoAsync(NuevaFactura nuevaFactura);
        Task<Result<int, int>> ObtenerNumeroSiguienteFactura();
        Task<Result<int, int>> CrearPdf(byte[] pdf, int numeroFactura);
        Task<Result<FacturaDescarga, int>> ObtenerFacura(int facturaId);
    }
}
