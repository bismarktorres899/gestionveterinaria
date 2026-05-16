using GestionVeterinaria.Application.DTOs.CitaVeterinaria;
using GestionVeterinaria.Application.Interface.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GestionVeterinaria.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CitaVeterinariaControlle : ControllerBase
    {



        private readonly ICitaService _citaService;

        // Aquí el sistema inyecta el servicio que vimos en tu imagen image_6332e3.jpg
        public CitaVeterinariaControlle(ICitaService citaService)
        {
            _citaService = citaService;
        }

        // Este es el método que "tira" toda la información (Mascota, Dueño, etc.)
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var citas = await _citaService.ObtenerTodasAsync();
            return Ok(citas);
        }

        // Este es el método para agendar la cita enviando solo los IDs
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CitaCrearDto dto)
        {
            if (dto == null) return BadRequest();

            await _citaService.CrearCitaAsync(dto);
            return Ok(new { mensaje = "Cita creada con éxito" });
        }
    }




}





