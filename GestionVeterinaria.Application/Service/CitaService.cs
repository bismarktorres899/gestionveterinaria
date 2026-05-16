
using GestionVeterinaria.Application.DTOs.CitaVeterinaria;
using GestionVeterinaria.Application.Interface.Repository;
using GestionVeterinaria.Application.Interface.Service;
using GestionVeterinaria.Domain.Entities;

namespace GestionVeterinaria.Application.Service
{
    public class CitaService : ICitaService
    {
        private readonly ICitaRepository _repo;

        public CitaService(ICitaRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<CitaDetalleDto>> ObtenerTodasAsync()
        {
            var citas = await _repo.GetAllWithDetailsAsync();

            return citas.Select(c => new CitaDetalleDto
            {
                Id = c.Id,
                Fecha = c.Fecha,
                Motivo = c.Motivo,
                Estado = c.Estado,
                // Verificamos que Mascota no sea nula antes de pedir el nombre
                NombreMascota = c.Mascota != null ? c.Mascota.Nombre : "Sin mascota",
                // Verificamos Mascota y Persona para el dueño
                NombreDueño = (c.Mascota != null && c.Mascota.Persona != null)
                  ? c.Mascota.Persona.Nombre
                  : "Sin dueño",
                // Para el veterinario (ApplicationUser)
                NombreVeterinario = c.Veterinario != null ? c.Veterinario.UserName : "Sin asignar",
                // Para el medicamento
                MedicamentoNombre = c.Medicamento != null ? c.Medicamento.Nombre : "Sin medicamento"

            });
        }

        public async Task CrearCitaAsync(CitaCrearDto dto)
        {
            var nuevaCita = new CitaVeterinaria
            {
                Fecha = dto.Fecha,
                Motivo = dto.Motivo,
                MascotaId = dto.MascotaId,
                IdVeter = dto.IdVeter,
                MedicamentoId = dto.MedicamentoId
            };
            await _repo.AddAsync(nuevaCita);
        }




    }
}
