using Dapper;
using Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Models;
using Models.Logins;
using Models.Usuarios;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Services
{
    public class LoginService : ILoginService
    {
        private readonly IAromaseoLimpiezClient _aromaseoLimpiezClient;
        private readonly string _jwtKey;
        private readonly IUsuarioService _usuarioService;

        public LoginService(IAromaseoLimpiezClient aromaseoLimpiezClient, IConfiguration configuration, IUsuarioService usuarioService)
        {
            _aromaseoLimpiezClient = aromaseoLimpiezClient;
            _jwtKey = configuration["JWT:Key"];
            _usuarioService = usuarioService;
        }

        public async Task<Result<string, int>> GenerarTokenLogin(Login login)
        {
            string query = @"
                select u.id as Id, u.contrasena as Contrasena from usuario u where correo = @correo
            ";

            var result = await _aromaseoLimpiezClient.connection.QueryFirstOrDefaultAsync<DatosToken>(query, new
            {
                correo = login.Username
            });

            if (result == null) 
                return Result<string, int>.Failure("Usuario o Contrasena incorrectos", StatusCodes.Status404NotFound);

            bool verifyPassword = BCrypt.Net.BCrypt.Verify(login.Password, result.Contrasena);

           if(!verifyPassword)
                return Result<string, int>.Failure("Usuario o Contrasena incorrectos", StatusCodes.Status404NotFound);

            var datosUsuario = await _usuarioService.ObtenerUsuarioId(result.Id);
            var token = GenerarToken(datosUsuario.Value);

            if (token == null)
                return Result<string, int>.Failure("Error al generar el token", StatusCodes.Status500InternalServerError);

            return Result<string, int>.Success(token, StatusCodes.Status200OK);
        }


        public string GenerarToken(Usuario usuario)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, $"{usuario.Nombres} {usuario.Apellidos}"),
                new Claim(ClaimTypes.Email, usuario.Correo),
                new Claim(ClaimTypes.Role, usuario.Rol)
            };

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
