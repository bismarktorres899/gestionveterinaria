using GestionVeterinaria.Application.DTOs.Categoria;
using GestionVeterinaria.Application.Interface.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GestionVeterinaria.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {

        private readonly ICategoriaService _service;

        // Inyección de dependencia del servicio
        public CategoriaController(ICategoriaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var categorias = await _service.ListarCategorias();
            return Ok(categorias);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CategoriaDto categoriaDto)
        {
            if (categoriaDto == null)
            {
                return BadRequest("Datos inválidos");
            }

            await _service.GuardarCategoria(categoriaDto);
            return Ok(new { mensaje = "Categoría registrada con éxito" });
        }



    }
}
