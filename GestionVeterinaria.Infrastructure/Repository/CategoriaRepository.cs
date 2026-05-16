

using GestionVeterinaria.Application.Interface.Repository;
using GestionVeterinaria.Domain.Entities;
using GestionVeterinaria.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionVeterinaria.Infrastructure.Repository
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoriaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Categoria>> GetAllAsync()
        {
            return await _context.Categorias.ToListAsync();
        }

        public async Task<Categoria?> GetByIdAsync(int id)
        {
            return await _context.Categorias.FindAsync(id);
        }

        public async Task AddAsync(Categoria categoria)
        {
            await _context.Categorias.AddAsync(categoria);
            await _context.SaveChangesAsync();
        }


    }
}
