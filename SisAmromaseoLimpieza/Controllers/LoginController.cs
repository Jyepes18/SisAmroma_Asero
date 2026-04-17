using Interfaces;
using Microsoft.AspNetCore.Mvc;
using Models.Logins;

namespace SisAmromaseoLimpieza.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class LoginController : Controller
    {
        private readonly ILoginService _loginService;

        public LoginController(ILoginService loginService)
        {
            _loginService = loginService;
        }

        [HttpPost]
        [Route("iniciar-sesion")]
        public async Task<IActionResult> IniciarSesion([FromBody] Login login)
        {
            var result = await _loginService.GenerarTokenLogin(login);
            return Ok(result);
        }
    }
}
