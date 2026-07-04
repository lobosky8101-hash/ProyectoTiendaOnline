using Microsoft.AspNetCore.Mvc;
using TiendaOnlineAPI.Models;
using TiendaOnlineAPI.Repositories;
using TiendaOnlineAPI.Services;

namespace TiendaOnlineAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly LoginRepository _loginRepository;
        private readonly JwtService _jwtService;

        public AuthController(LoginRepository loginRepository, JwtService jwtService)
        {
            _loginRepository = loginRepository;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var usuario = await _loginRepository.ObtenerUsuario(request.Usuario, request.Password);

            if (usuario == null)
            {
                return Unauthorized(new
                {
                    mensaje = "Usuario o contraseña incorrectos."
                });
            }

            LoginResponse respuesta = new LoginResponse();
            UsuarioRespuesta usuarioRespuesta = new UsuarioRespuesta();

            var resultadoToken = _jwtService.GenerarToken(usuario);

            respuesta.mensaje = "Login correcto";
            respuesta.token = resultadoToken.Token;
            respuesta.Expira = resultadoToken.Expira;

            usuarioRespuesta.id = usuario.Id;
            usuarioRespuesta.Usuario = usuario.Usuario;
            usuarioRespuesta.Correo = usuario.Correo;

            respuesta.usuario = usuarioRespuesta;

            return Ok(respuesta);

            //return Ok(new
            //{
            //    mensaje = "Login correcto",
            //    token = resultadoToken.Token,
            //    expira = resultadoToken.Expira,
            //    usuario = new
            //    {
            //        usuario.Id,
            //        usuario.Usuario,
            //        usuario.Correo
            //    }
            //});
        }
    }
}
