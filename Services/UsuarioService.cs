using Interfaces;
using Models;
using Models.Usuarios;
using Dapper;
using Microsoft.AspNetCore.Http;

namespace Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IAromaseoLimpiezClient _aromaseoLimpiezClient;

        public UsuarioService(IAromaseoLimpiezClient aromaseoLimpiezClient)
        {
            _aromaseoLimpiezClient = aromaseoLimpiezClient;
        }


        public async Task<Result<List<Usuario>, int>> ObtenerUsuarios()
        {
            string query = @"
                select 
                    u.id AS Id,
                    u.nombres AS Nombres,
                    u.apellidos AS Apellidos,
                    u.empresa AS Empresa,
                    u.documento AS Documento,
                    u.correo AS Correo,
                    u.telefono AS Telefono,
                    u.ubicacion AS Ubicacion,
                    r.rol AS Rol,
                    u.contrasena AS Contrasena
                from usuario u 
                inner join rol r ON r.id = u.rol_id 

            ";

            var result = await _aromaseoLimpiezClient.connection.QueryAsync<Usuario>(query);

            if (result == null)
                return Result<List<Usuario>, int>.Failure("No se encontro al usuario", StatusCodes.Status404NotFound);

            return Result<List<Usuario>, int>.Success(result.ToList(), StatusCodes.Status200OK);
        }
        /// <summary>
        /// Este metodo se encarga de buscar un usuario por su id 
        /// </summary>
        /// <param name="usuarioId">indentificador del usuario</param>
        /// <returns></returns>
        public async Task<Result<Usuario, int>> ObtenerUsuarioId(int usuarioId)
        {
            string query = @"
                select 
                    u.id AS Id,
                    u.nombres AS Nombres,
                    u.apellidos AS Apellidos,
                    u.empresa AS Empresa,
                    u.documento AS Documento,
                    u.correo AS Correo,
                    u.telefono AS Telefono,
                    u.ubicacion AS Ubicacion,
                    r.rol AS Rol,
                    u.contrasena AS Contrasena
                from usuario u 
                inner join rol r ON r.id = u.rol_id 
                where u.id = @Id
            ";

            var result = await _aromaseoLimpiezClient.connection.QueryFirstOrDefaultAsync<Usuario>(query, new
            {
                Id = usuarioId
            });

            if (result == null)
                return Result<Usuario, int>.Failure("No se encontro al usuario", StatusCodes.Status404NotFound);

            return Result<Usuario, int>.Success(result, StatusCodes.Status200OK);
        }

        /// <summary>
        /// Crea un usnario segun el modelo de => RU_Usuario
        /// </summary>
        /// <param name="crearUsuario">Modelo de los datos necesarios para crear usuario</param>
        /// <returns></returns>
        public async Task<Result<string, int>> CrearUsuario(RU_Usuario crearUsuario)
        {
            string query = @"
                insert into usuario (nombres, apellidos, empresa, documento, correo, telefono, ubicacion, rol_id, contrasena) 
                values (@Nombres, @Apellidos, @Empresa, @Documento, @Correo, @Telefono, @Ubicacion, @Rol, @Contrasena)
            ";

            string hashContrasena = BCrypt.Net.BCrypt.HashPassword(crearUsuario.Contrasena);

            var result = await _aromaseoLimpiezClient.connection.ExecuteAsync(query, new
            {
                Nombres = crearUsuario.Nombres,
                Apellidos = crearUsuario.Apellidos,
                Empresa = crearUsuario.Empresa,
                Documento = crearUsuario.Documento,
                Correo = crearUsuario.Correo,
                Telefono = crearUsuario.Telefono,
                Ubicacion = crearUsuario.Ubicacion,
                Rol = crearUsuario.Rol,
                Contrasena = hashContrasena
            });

            if (result == 0)
                return Result<string, int>.Failure("No se pudo crear el usuario", StatusCodes.Status400BadRequest);

            return Result<string, int>.Success("Usuario creado exitosamente", StatusCodes.Status201Created);
        }

        /// <summary>
        /// Actualiza un usuario segun su id y el modelo de => RU_Usuario, se pueden actualizar todos los campos del usuario excepto la contraseña
        /// </summary>
        /// <param name="usuarioId">idnetificador del usuario</param>
        /// <param name="actualizarUsuario">datos que se va a actualizar</param>
        /// <returns></returns>
        public async Task<Result<string, int>> ActualizarUsuario(int usuarioId, RU_Usuario actualizarUsuario)
        {
            string query = @"
                update usuario 
                set 
                    nombres = @Nombres,
                    apellidos = @Apellidos,
                    empresa = @Empresa,
                    documento = @Documento,
                    correo = @Correo,
                    telefono = @Telefono,
                    ubicacion = @Ubicacion,
                    rol_id = @Rol
                where id = @Id
                and not exists (
                    select 1 
                    from usuario 
                    where (documento = @Documento or telefono = @Telefono)
                    and id <> @Id
                )
            ";

            var result = await _aromaseoLimpiezClient.connection.ExecuteAsync(query, new
            {
                Id = usuarioId,
                Nombres = actualizarUsuario.Nombres,
                Apellidos = actualizarUsuario.Apellidos,
                Empresa = actualizarUsuario.Empresa,
                Documento = actualizarUsuario.Documento,
                Correo = actualizarUsuario.Correo,
                Telefono = actualizarUsuario.Telefono,
                Ubicacion = actualizarUsuario.Ubicacion,
                Rol = actualizarUsuario.Rol
            });

            if(result == 0)
                return Result<string, int>.Failure("No se pudo actualizar el usuario", StatusCodes.Status400BadRequest);

            return Result<string, int>.Success("Usuario actualizado exitosamente", StatusCodes.Status200OK);
        }

        /// <summary>
        /// Trae todos los usuarios de forma paginada
        /// </summary>
        /// <param name="pagina"></param>
        /// <param name="cantidad"></param>
        /// <returns></returns>
        public async Task<Result<IList<Usuario>, int>> ObtenerUsuariosPaginados(int pagina, int cantidad)
        {
            string query = @"
                select 
                    u.id AS Id,
                    u.nombres AS Nombres,
                    u.apellidos AS Apellidos,
                    u.empresa AS Empresa,
                    u.documento AS Documento,
                    u.correo AS Correo,
                    u.telefono AS Telefono,
                    u.ubicacion AS Ubicacion,
                    r.rol AS Rol
                from usuario u 
                inner join rol r ON r.id = u.rol_id 
                order by u.id
                offset @Offset rows
                fetch next @Cantidad rows only
            ";

            var result = await _aromaseoLimpiezClient.connection.QueryAsync<Usuario>(query, new
            {
                Offset = (pagina - 1) * cantidad,
                Cantidad = cantidad
            });

            if (result == null || !result.Any())
                return Result<IList<Usuario>, int>.Failure("No se encontraron usuarios", StatusCodes.Status404NotFound);

            return Result<IList<Usuario>, int>.Success(result.ToList(), StatusCodes.Status200OK);
        }
    }
}
