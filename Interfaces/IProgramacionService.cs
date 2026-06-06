using Models;
using Models.Pedidos;
using Models.Productos;

namespace Interfaces
{
    public interface IProgramacionService
    {
        Task<Result<string, int>> CrearProgramacion(RU_Programacion crearProgramacion);
        Task CrearDetalleProgramacion(int pedidoId, List<DetalleProgramacion> DetallesPedidos);
        Task<Result<string, int>> ActualizarProgramacion(int pedidoId, RU_Programacion crearProgramacion);
        Task ActualizarDetalleProgramacion(int pedidoId, List<DetalleProgramacion> DetallesPedidos);
        Task<Result<ProgramacionDetalle, int>> ObtenerProgramacion(int pedidoId);

        Task<Result<PagedResponse<ProgramacionPaginado>, int>> ObtenerProgramacionPaginados(int pagina, int cantidad,
            ProgramacionFilter filter);
        Task<Result<string, int>> CambiarEstadoProgramacion(int pedidoId);
    }
}
