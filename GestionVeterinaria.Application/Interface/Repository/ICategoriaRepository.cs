

using GestionVeterinaria.Domain.Entities;

namespace GestionVeterinaria.Application.Interface.Repository
{
    public interface ICategoriaRepository
    {


        Task<IEnumerable<Categoria>> GetAllAsync();
        Task<Categoria?> GetByIdAsync(int id);
        Task AddAsync(Categoria categoria);

    }
}
