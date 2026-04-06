using Models;
using Models.Deudas;
using Models.Facturas;
using Models.Pedidos;
using Models.Usuarios;

namespace Interfaces
{
    public interface IDeudaService
    {
        Task<Result<string, int>> CrearDeudaFactura(int pedidoId, CrearDeuda crearDeuda);
        NuevaFactura CrearObjetoParaNuevaFactura(Usuario usuario, CrearDeuda crearDeuda, decimal valorTotal, PedidoDetalle pedidoDetalle, int numeroFactura);
        Task<List<Deuda>> PaginarDeudas(int pagina, int cantidad);
    }
}
