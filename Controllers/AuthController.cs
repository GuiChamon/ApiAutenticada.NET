using DotNetApiSwaggerAuth.Models;
using DotNetApiSwaggerAuth.Services;
using Microsoft.AspNetCore.Mvc;

namespace DotNetApiSwaggerAuth.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UsuarioService _usuarioService;

        public AuthController(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] Usuario login)
        {
            var token = _usuarioService.Login(login);
            if (token == null)
                return Unauthorized(new { message = "Usuário ou senha inválidos." });
            return Ok(new { token });
        }
    }
}