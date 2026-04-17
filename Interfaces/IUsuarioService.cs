using Models;
using Models.Usuarios;

namespace Interfaces
{
    public interface IUsuarioService
    {
        Task<Result<List<Usuario>, int>> ObtenerUsuarios();
        Task<Result<Usuario, int>> ObtenerUsuarioId(int usuarioId);
        Task<Result<string, int>> CrearUsuario(RU_Usuario crearUsuario);
        Task<Result<string, int>> ActualizarUsuario(int usuarioId, RU_Usuario actualizarUsuario);
        Task<Result<IList<Usuario>, int>> ObtenerUsuariosPaginados(int pagina, int cantidad);
    }
}
