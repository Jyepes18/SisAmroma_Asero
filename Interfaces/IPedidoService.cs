using Models;
using Models.Pedidos;
using Models.Productos;

namespace Interfaces
{
    public interface IPedidoService
    {
        Task<Result<string, int>> CrearPedido(RU_Pedido crearPedido);
        Task CrearDetallePedido(int pedidoId, List<DetallePedido> DetallesPedidos);
        Task<Result<string, int>> ActualizarPedido(int pedidoId, RU_Pedido crearPedido);
        Task ActualizarDetallePedido(int pedidoId, List<DetallePedido> DetallesPedidos);
        Task<Result<PedidoDetalle, int>> ObtenerPedido(int pedidoId);
        Task<Result<IList<PedidoPaginado>, int>> ObtenerPedidosPaginados(int pagina, int cantidad);
        Task<Result<string, int>> CambiarEstadoPedido(int pedidoId);
    }
}
