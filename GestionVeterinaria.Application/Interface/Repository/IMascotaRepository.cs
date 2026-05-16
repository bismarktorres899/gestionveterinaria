

using GestionVeterinaria.Domain;

namespace GestionVeterinaria.Application.Interface.Repository
{
    public interface IMascotaRepository
    {

        Task<IEnumerable<Mascota>> ObtenerTodasAsync();
        Task<Mascota?> ObtenerPorIdAsync(int id);
        Task AgregarAsync(Mascota mascota);
        Task ActualizarAsync(Mascota mascota);
        Task EliminarAsync(Mascota mascota);


    }
}
