
using AutoMapper;
using GestionVeterinaria.Application.DTOs.Medicamento;
using GestionVeterinaria.Application.Interface.Service;
using GestionVeterinaria.Application.Response;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;





namespace GestionVeterinaria.Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
 


    public class MedicamentoController : ControllerBase
    {

        private readonly IMedicamentoService _service;
        private readonly IMapper _mapper;

        public MedicamentoController(IMedicamentoService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

      

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MedicamentoDto>>> ObtenerTodos([FromQuery] int pagina = 1, [FromQuery] int tamanio = 10)
        {
            // Lógica similar al video pero aplicada a medicamentos
            var registros = await _service.ObtenerMedicamentoDtosAsync(pagina, tamanio);
            var total = await _service.ContarAsync();

            // Usamos la respuesta paginada genérica que viste en el ejemplo
            return Ok(new RespuestaPaginada<MedicamentoDto>(registros, total, pagina, tamanio));

        }


        [HttpGet("buscar")]
        public async Task<ActionResult<RespuestaPaginada<MedicamentoDto>>> Buscar([FromQuery] string valor, [FromQuery] int pagina = 1, [FromQuery] int tamanio = 10)
        {
            // 1. Llamamos al servicio pasando el valor de búsqueda (ej. "Amoxicilina")
            var registros = await _service.BuscarMedicamentoDtosAsync(valor, pagina, tamanio);

            // 2. Contamos cuántos registros coinciden con esa búsqueda específica
            var total = await _service.ContarBusquedaAsync(valor);

            // 3. Retornamos la misma estructura de RespuestaPaginada
            return Ok(new RespuestaPaginada<MedicamentoDto>(registros, total, pagina, tamanio));
        }

        [HttpGet("{id:int}", Name = "ObtenerMedicamento")]
        public async Task<ActionResult<MedicamentoDto>> ObtenerMedicamento(int id)
        {
            // 1. Buscamos el medicamento específico en el servicio
            var registro = await _service.ObtenerPorIdAsync(id);

            // 2. Si no existe, devolvemos un 404 Not Found
            if (registro == null)
            {
                return NotFound("El medicamento solicitado no existe.");
            }

            // 3. Si existe, devolvemos el DTO con un 200 OK
            return Ok(registro);
        }


        [HttpPost]
        public async Task<ActionResult<MedicamentoDto>> Crear([FromBody] MedicamentoCrearDto request)
        {
            // 1. Validamos que el modelo sea correcto (marcas, nombres, etc.)
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // 2. Mapeamos manualmente o usamos AutoMapper para pasar de Request a DTO de Aplicación
            // En tu caso, los campos serían los de un medicamento:
            var dato = new MedicamentoCrearDto
            {
                Nombre = request.Nombre,
                Marca = request.Marca,
                Descripcion = request.Descripcion,
                Precio = request.Precio,
                Estado = "Activo" // Podemos asignar un estado por defecto
            };

            // 3. Llamamos al servicio para guardar en la base de datos
            var registroCreado = await _service.CrearAsync(dato,"");

            // 4. Retornamos la ruta donde se puede consultar el nuevo medicamento (el GET por ID que hicimos antes)
            return CreatedAtRoute("ObtenerMedicamento", new { id = registroCreado.Id }, registroCreado);
        }


      
        [HttpPut("{id}")]
        public async Task<ActionResult<MedicamentoDto>> Actualizar(int id, [FromBody] MedicamentoEditarDto request)
        {
            // Validamos el modelo
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Llamamos al servicio (pasamos id, el dto y null para la imagen)
            var resultado = await _service.ActualizarAsync(id, request, null);

            return Ok(resultado);
        }




        [HttpPatch("{id}/cambiar-estado")]
        public async Task<IActionResult> CambiarEstado(int id, [FromQuery] string disponible)
        {
            // Llamamos al método que acabas de escribir en el servicio
            await _service.CambiarEstadoAsync(id, disponible);

            return NoContent(); // 204 indica que el cambio se hizo con éxito
        }



    }
}
