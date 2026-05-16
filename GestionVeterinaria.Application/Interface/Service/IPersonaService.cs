

using GestionVeterinaria.Application.DTOs.Persona;
using GestionVeterinaria.Domain.Entities;

namespace GestionVeterinaria.Application.Interface.Service
{
    public interface IPersonaService
    {

        Task<IEnumerable<PersonaDto>> ObtenerTodos();
        Task<PersonaDto?> ObtenerPorId(int id);
        Task<PersonaDto> Crear(PersonaCrearDto personaDto);
        Task Actualizar(int id, PersonaCrearDto personaDto);
        Task Eliminar(int id);


    }
}
