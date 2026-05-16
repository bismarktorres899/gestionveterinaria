
using GestionVeterinaria.Application.Interface.Repository;
using GestionVeterinaria.Domain.Entities;
using GestionVeterinaria.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionVeterinaria.Infrastructure.Repository
{
    public class CitaRepository : ICitaRepository
    {
        private readonly ApplicationDbContext _context;

        public CitaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CitaVeterinaria>> GetAllWithDetailsAsync()
        {
            return await _context.Citas
                .Include(c => c.Mascota)
                    .ThenInclude(m => m.Persona) // Aquí es donde traemos al dueño
                .Include(c => c.Veterinario)
                .Include(c => c.Medicamento)
                .ToListAsync();
        }

        public async Task AddAsync(CitaVeterinaria cita)
        {
            await _context.Citas.AddAsync(cita);
            await _context.SaveChangesAsync();
        }
    }


}

