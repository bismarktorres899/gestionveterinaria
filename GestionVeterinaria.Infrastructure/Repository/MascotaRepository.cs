
using GestionVeterinaria.Application.Interface.Repository;
using GestionVeterinaria.Domain;
using GestionVeterinaria.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionVeterinaria.Infrastructure.Repository
{
    public class MascotaRepository : IMascotaRepository
    {
        private readonly ApplicationDbContext _context;

        // Aquí inyectamos el contexto que acabas de configurar
        public MascotaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Mascota>> ObtenerTodasAsync()
        {
            return await _context.Mascotas.ToListAsync();
        }

        public async Task<Mascota?> ObtenerPorIdAsync(int id)
        {
            return await _context.Mascotas.FindAsync(id);
        }

        public async Task AgregarAsync(Mascota mascota)
        {
            await _context.Mascotas.AddAsync(mascota);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Mascota mascota)
        {
            _context.Mascotas.Update(mascota);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(Mascota mascota)
        {
            _context.Mascotas.Remove(mascota);
            await _context.SaveChangesAsync();


        }
    }
}
