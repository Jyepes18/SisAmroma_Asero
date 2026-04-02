using Models;
using Models.Usuarios;

namespace Interfaces
{
    public interface IUsuarioService
    {
        Task<Result<Usuario, int>> ObtenerUsuarioId(int usuarioId);
    }
}
