

using GestionVeterinaria.Application.DTOs.Medicamento;


namespace GestionVeterinaria.Application.Interface.Service
{
    public interface IMedicamentoService
    {

        Task<MedicamentoDto?> ObtenerPorIdAsync(int id);


  
        Task<IEnumerable<MedicamentoDto>> ObtenerMedicamentoDtosAsync(int pagina, int tamano);

      
        Task<IEnumerable<MedicamentoDto>> BuscarMedicamentoDtosAsync(string valor, int pagina, int tamano);

        Task<int> ContarAsync();

        Task<int> ContarBusquedaAsync(string valor);

        Task<MedicamentoDto> CrearAsync(MedicamentoCrearDto dto, string imageUrl);

        Task<MedicamentoDto> ActualizarAsync(int id, MedicamentoEditarDto dto, string? nuevaImageUrl);
        Task CambiarEstadoAsync(int id, string Estado);
       
    }
}
