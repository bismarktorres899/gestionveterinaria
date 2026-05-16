

using GestionVeterinaria.Application.DTOs.Persona;
using GestionVeterinaria.Application.Interface.Service;
using GestionVeterinaria.Application.Interface.Repository;
using GestionVeterinaria.Domain.Entities;


namespace GestionVeterinaria.Application.Service
{
    public class PersonaService : IPersonaService
    {
        private readonly IPersonaRepository _personaRepository;

        public PersonaService(IPersonaRepository personaRepository)
        {
            _personaRepository = personaRepository;
        }

        public async Task<IEnumerable<PersonaDto>> ObtenerTodos()
        {
            var personas = await _personaRepository.GetAllAsync();

            // Mapeo manual de Entidad a DTO
            return personas.Select(p => new PersonaDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Direccion = p.Direccion,
                CategoriaId = p.CategoriaId
            });
        }

        public async Task<PersonaDto?> ObtenerPorId(int id)
        {
            var p = await _personaRepository.GetByIdAsync(id);
            if (p == null) return null;

            return new PersonaDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Direccion = p.Direccion,
                CategoriaId = p.CategoriaId
            };
        }

        public async Task<PersonaDto> Crear(PersonaCrearDto dto)
        {
            var nuevaPersona = new Persona
            {
                Nombre = dto.Nombre,
                Direccion = dto.Direccion,
                CategoriaId = dto.CategoriaId
            };

            await _personaRepository.AddAsync(nuevaPersona);

            return new PersonaDto
            {
                Id = nuevaPersona.Id,
                Nombre = nuevaPersona.Nombre,
                Direccion = nuevaPersona.Direccion,
                CategoriaId = nuevaPersona.CategoriaId
            };
        }

        public async Task Actualizar(int id, PersonaCrearDto dto)
        {
            var personaExistente = await _personaRepository.GetByIdAsync(id);
            if (personaExistente == null) throw new Exception("Persona no encontrada");

            personaExistente.Nombre = dto.Nombre;
            personaExistente.Direccion = dto.Direccion;
            personaExistente.CategoriaId = dto.CategoriaId;

            await _personaRepository.UpdateAsync(personaExistente);
        }

        public async Task Eliminar(int id)
        {
            await _personaRepository.DeleteAsync(id);
        }



    }
}
