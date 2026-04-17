using Models;
using Models.Productos;
using Models.Usuarios;

namespace Interfaces
{
    public interface IProductoService
    {
        Task<Result<string, int>> CrearProducto(CUProducto producto);
        Task<Result<string, int>> ActualizarProducto(int productoId, CUProducto producto);
        Task<Result<Producto, int>> ObtenerProducto(int productoId);
        Task<Result<IList<Producto>, int>> ObtenerProductosPaginados(int pagina, int cantidad);
        Task<Result<List<Producto>, int>> ObtenerProductos();
    }
}
