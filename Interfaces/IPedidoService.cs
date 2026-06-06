using Models;
using Models.Deudas;
using Models.Facturas;
using Models.Pedidos;
using Models.Usuarios;

namespace Interfaces
{
    public interface IPedidoService
    {
        Task<Result<string, int>> CrearPedido(int pedidoId, CrearPedido crearPedido);
        NuevaFactura CrearObjetoParaNuevaPedido(Usuario usuario, CrearPedido crearPedido, decimal valorTotal, ProgramacionDetalle programacionDetalle, int numeroFactura);
        Task<List<Pedido>> PaginarPedido(int pagina, int cantidad);
        Task<Result<ObtenerPedido, int>> ObtenerPedido(int pedidoId);
    }
}
