using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GestionVeterinaria.Application.DTOs.Mascota;
using GestionVeterinaria.Application.Interface.Service;



namespace GestionVeterinaria.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MascotasController : ControllerBase
    {
        private readonly IMascotaService _mascotaService;

        // Inyectamos el servicio de mascotas
        public MascotasController(IMascotaService mascotaService)
        {
            _mascotaService = mascotaService;
        }

        // 1. Obtener todas las mascotas
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var mascotas = await _mascotaService.ObtenerMascotasDtosAsync();
            return Ok(mascotas);
        }

        // 2. Obtener una mascota por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var mascota = await _mascotaService.ObtenerPorIdAsync(id);
            if (mascota == null) return NotFound();
            return Ok(mascota);
        }

        // 3. Crear una nueva mascota
        [HttpPost]
        public async Task<IActionResult> Create(MascotaCrearDto dto)
        {
            var result = await _mascotaService.CrearAsync(dto);
            return Ok(result);
        }

        // 4. Actualizar una mascota
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, MascotaEditarDto dto)
        {
            var result = await _mascotaService.ActualizarAsync(id, dto);
            return Ok(result);
        }

        // 5. Cambiar estado (Activo/Inactivo)
        [HttpPatch("{id}/estado")]
        public async Task<IActionResult> PatchEstado(int id, [FromBody] string estado)
        {
            await _mascotaService.CambiarEstadoAsync(id, estado);
            return NoContent();




        }
    }
}
