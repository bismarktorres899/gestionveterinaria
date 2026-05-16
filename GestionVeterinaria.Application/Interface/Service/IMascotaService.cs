

using GestionVeterinaria.Application.DTOs.Mascota;


namespace GestionVeterinaria.Application.Interface.Service
{
    public interface IMascotaService
    {
        // Obtener una mascota específica por su ID
        Task<MascotaDto?> ObtenerPorIdAsync(int id);

        // Obtener la lista completa de mascotas
        Task<IEnumerable<MascotaDto>> ObtenerMascotasDtosAsync();

        // Registrar una nueva mascota
        Task<MascotaDto> CrearAsync(MascotaCrearDto dto);

        // Actualizar datos de una mascota existente
        Task<MascotaDto> ActualizarAsync(int id, MascotaEditarDto dto);

        // Método para cambiar el estado (Activo/Inactivo)
        Task CambiarEstadoAsync(int id, string estado);




    }
}
