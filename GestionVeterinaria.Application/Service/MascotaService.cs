
using AutoMapper;
using GestionVeterinaria.Application.DTOs.Mascota;
using GestionVeterinaria.Application.Interface.Service;
using GestionVeterinaria.Application.Interface.Repository;
using GestionVeterinaria.Domain;



namespace GestionVeterinaria.Application.Service
{
    public class MascotaService : IMascotaService
    {


        private readonly IMascotaRepository _repository;
        private readonly IMapper _mapper;

        // Constructor: Aquí inyectamos el repositorio y el mapper
        public MascotaService(IMascotaRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<MascotaDto?> ObtenerPorIdAsync(int id)
        {
            var mascota = await _repository.ObtenerPorIdAsync(id);
            return _mapper.Map<MascotaDto>(mascota);
        }

        public async Task<IEnumerable<MascotaDto>> ObtenerMascotasDtosAsync()
        {
            var mascotas = await _repository.ObtenerTodasAsync();
            return _mapper.Map<IEnumerable<MascotaDto>>(mascotas);
        }

        public async Task<MascotaDto> CrearAsync(MascotaCrearDto dto)
        {
            // Convertimos el DTO a Entidad para guardarlo
            var mascota = _mapper.Map<Mascota>(dto);
            await _repository.AgregarAsync(mascota);

            // Retornamos el DTO de la mascota recién creada
            return _mapper.Map<MascotaDto>(mascota);
        }

        public async Task<MascotaDto> ActualizarAsync(int id, MascotaEditarDto dto)
        {
            var registro = await _repository.ObtenerPorIdAsync(id);
            if (registro == null) throw new InvalidOperationException("Mascota no encontrada.");

            // Usamos AutoMapper para pasar los cambios del DTO al registro existente
            _mapper.Map(dto, registro);

            await _repository.ActualizarAsync(registro);
            return _mapper.Map<MascotaDto>(registro);
        }

        public async Task CambiarEstadoAsync(int id, string estado)
        {
            if (id <= 0) throw new ArgumentException("El ID debe ser mayor que cero.");

            var registro = await _repository.ObtenerPorIdAsync(id);
            if (registro == null) throw new InvalidOperationException("Mascota no encontrada.");

            // Actualizamos solo el estado (puedes añadir un campo Estado en tu entidad si no lo tienes)
            // registro.Estado = estado; 

            await _repository.ActualizarAsync(registro);




        }
    }
}

