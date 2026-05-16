using GestionVeterinaria.Application.DTOs.Persona;
using GestionVeterinaria.Application.Interface.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GestionVeterinaria.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonaController : ControllerBase
    {
        private readonly IPersonaService _personaService;

        public PersonaController(IPersonaService personaService)
        {
            _personaService = personaService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var personas = await _personaService.ObtenerTodos();
            return Ok(personas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var persona = await _personaService.ObtenerPorId(id);
            if (persona == null) return NotFound();
            return Ok(persona);
        }

        [HttpPost]
        public async Task<IActionResult> Create(PersonaCrearDto personaDto)
        {
            var nuevaPersona = await _personaService.Crear(personaDto);
            return Ok(nuevaPersona);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PersonaCrearDto personaDto)
        {
            try
            {
                await _personaService.Actualizar(id, personaDto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _personaService.Eliminar(id);
            return NoContent();
        }


    }
}
