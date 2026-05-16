using GestionVeterinaria.Application.DTOs.ApplicationUser;
using GestionVeterinaria.Application.Interface.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GestionVeterinaria.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {

        private readonly IUsuarioService _usuarioService;

        // Inyectamos el servicio que acabamos de corregir
        public UsuariosController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] UserDto userDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var resultado = await _usuarioService.RegistrarUsuarioAsync(userDto);

            if (resultado)
            {
                return Ok(new { mensaje = "Usuario creado exitosamente" });
            }

            return BadRequest(new { mensaje = "Error al intentar registrar el usuario" });
        }

        [HttpGet("listar")]
        public async Task<IActionResult> Listar()
        {
            var usuarios = await _usuarioService.ObtenerUsuariosAsync();
            return Ok(usuarios);
        }
    }

}

