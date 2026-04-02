using Interfaces;
using Models;
using Models.Usuarios;

namespace Services
{
    public class UsuarioService : IUsuarioService
    {
        public async Task<Result<Usuario, int>> ObtenerUsuarioId(int usuarioId)
        {
            return null;
        }
    }
}
