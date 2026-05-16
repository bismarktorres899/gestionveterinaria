

using AutoMapper;
using GestionVeterinaria.Application.DTOs.Medicamento;
using GestionVeterinaria.Application.Interface.Repository;
using GestionVeterinaria.Application.Interface.Service;
using GestionVeterinaria.Domain.Entities;

namespace GestionVeterinaria.Application.Service
{
    public class MedicamentoService : IMedicamentoService
    {



        private readonly IMedicamentoRepository _repository;
        private readonly IImageStorageService _imageStorageService;
        private readonly IMapper _mapper;

        public MedicamentoService(IMedicamentoRepository repository, IImageStorageService imageStorageService, IMapper mapper)
        {
            _repository = repository;
            _imageStorageService = imageStorageService;
            _mapper = mapper;
        }

        public async Task<MedicamentoDto> ActualizarAsync(int id, MedicamentoEditarDto dto, string? nuevaImageUrl)
        {

            // 1. Buscamos si el medicamento existe en tu base de datos
            var registro = await _repository.ObtenerPorIdAsync(id);

            if (registro == null)
            {
                throw new InvalidOperationException("Registro no encontrado.");
            }





            // 2. Guardamos la URL actual antes de cambiarla (por si hay que borrarla de la nube)
            var imagenAnterior = registro.UrlImagen;

            // 3. Mapeamos los cambios que vienen en el DTO al registro original
            _mapper.Map(dto, registro);

            // 4. Si el usuario mandó una imagen nueva, la actualizamos en el registro
            if (!string.IsNullOrEmpty(nuevaImageUrl))
            {
                registro.UrlImagen = nuevaImageUrl;
            }

            try
            {
                // 5. Intentamos guardar los cambios en la base de datos
                await _repository.ActualizarAsync(registro);

                // 6. Si todo salió bien y había una imagen nueva, borramos la anterior de Cloudinary
                if (!string.IsNullOrEmpty(nuevaImageUrl) && !string.IsNullOrEmpty(imagenAnterior))
                {
                    await _imageStorageService.EliminarImagenAsync(imagenAnterior);
                }

                // 7. Retornamos el medicamento ya actualizado convertido a DTO
                return _mapper.Map<MedicamentoDto>(registro);
            }
            catch
            {
                // 8. Si algo falla al guardar en la BD, borramos la imagen nueva que se subió para no dejar basura
                if (!string.IsNullOrEmpty(nuevaImageUrl))
                {
                    await _imageStorageService.EliminarImagenAsync(nuevaImageUrl);
                }
                throw;

            }

        }

        public async Task<IEnumerable<MedicamentoDto>> BuscarMedicamentoDtosAsync(string valor, int pagina, int tamano)
        {


            // Buscamos los registros en el repositorio usando los parámetros de paginación
            var registros = await _repository
                .BuscarMedicamentosAsync(valor, pagina, tamano);

            // Mapeamos la lista de entidades a una lista de DTOs para el usuario
            return _mapper.Map<IEnumerable<MedicamentoDto>>(registros);

        }


        public async Task CambiarEstadoAsync(int id, string Estado)
        {
            // Validación de seguridad para el ID
            if (id <= 0)
            {
                throw new ArgumentException("El ID del medicamento debe ser mayor que cero.", nameof(id));
            }

            // Buscamos el medicamento por su ID
            var registro = await _repository.ObtenerPorIdAsync(id);

            // Si no existe, lanzamos la excepción tal cual hace el profesor
            if (registro == null)
            {
                throw new InvalidOperationException("Registro no encontrado.");
            }

            // Actualizamos la propiedad Estado con el valor que recibimos ("disponible")
            registro.Estado = Estado;

            // Guardamos el cambio en el repositorio
            await _repository.CambiarEstadoAsync(registro);
        }

        public async Task<int> ContarAsync()
        {
            return await _repository.ContarAsync();
        }

        public async Task<int> ContarBusquedaAsync(string valor)
        {
            return await _repository.ContarBusquedaAsync(valor);
        }

        public async Task<MedicamentoDto> CrearAsync(MedicamentoCrearDto dto , string imageUrl)
        {


            // 1. Mapeamos el DTO a la Entidad
            var registro = _mapper.Map<Medicamento>(dto);

            // 2. Le pasamos la URL de la imagen que viene del controlador
            registro.UrlImagen = imageUrl ?? "";

            try
            {
                // 3. Guardamos en la base de datos
                await _repository.CrearAsync(registro);

                // 4. Retornamos el resultado convertido a DTO
                return _mapper.Map<MedicamentoDto>(registro);
            }
            catch (Exception)
            {
                throw;













            }

        }

        public async Task<IEnumerable<MedicamentoDto>> ObtenerMedicamentoDtosAsync(int pagina, int tamano)
        {


            // Aquí NO usamos id, solo los registros paginados
            var registros = await _repository.ObtenerMedicamentosAsync(pagina, tamano);
            return _mapper.Map<IEnumerable<MedicamentoDto>>(registros);



        }

        public async Task<MedicamentoDto?> ObtenerPorIdAsync(int id)
        {
            // Aquí el 'id' sí existe porque está en el paréntesis de arriba
            if (id <= 0) throw new ArgumentException("ID inválido");

            var registro = await _repository.ObtenerPorIdAsync(id);

            if (registro == null) throw new KeyNotFoundException("No encontrado");

            return _mapper.Map<MedicamentoDto>(registro);
        }



    }
}
