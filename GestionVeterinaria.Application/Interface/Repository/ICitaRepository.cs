
using GestionVeterinaria.Domain.Entities;

namespace GestionVeterinaria.Application.Interface.Repository
{
    public  interface ICitaRepository
    {


        Task<IEnumerable<CitaVeterinaria>> GetAllWithDetailsAsync();
        Task AddAsync(CitaVeterinaria cita);
        // Puedes agregar Update o Delete después si los necesitas
    }


}

