
using GestionVeterinaria.Application.DTOs.CitaVeterinaria;


namespace GestionVeterinaria.Application.Interface.Service
{
    public interface ICitaService
    {
        Task<IEnumerable<CitaDetalleDto>> ObtenerTodasAsync();
        Task CrearCitaAsync(CitaCrearDto citaDto);

    }
}
