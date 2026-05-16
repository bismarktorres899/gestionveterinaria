

using GestionVeterinaria.Domain.Entities;

namespace GestionVeterinaria.Application.Interface.Repository
{
    public interface IMedicamentoRepository
    {

        Task<Medicamento?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Medicamento>> ObtenerMedicamentosAsync(int pagina, int tamano);
        Task<IEnumerable<Medicamento>> BuscarMedicamentosAsync(string valor, int pagina, int tamano);
        Task<bool> ExisteNombreAsync(string nombre);
        Task<int> ContarAsync();
        Task<int> ContarBusquedaAsync(string valor);

        Task CrearAsync(Medicamento medicamento);
        Task ActualizarAsync(Medicamento medicamento);
        Task CambiarEstadoAsync(Medicamento medicamento);



    }
}
