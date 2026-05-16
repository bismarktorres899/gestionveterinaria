
using GestionVeterinaria.Application.Interface.Repository;
using GestionVeterinaria.Application.Interface.Service;
using GestionVeterinaria.Domain.Entities;
using GestionVeterinaria.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace GestionVeterinaria.Infrastructure.Repository
{
    public class PersonaRepository : IPersonaRepository
    {


        private readonly ApplicationDbContext _context;

        public PersonaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Persona>> GetAllAsync()
        {
            return await _context.Personas.ToListAsync();
        }

        public async Task<Persona?> GetByIdAsync(int id)
        {
            return await _context.Personas.FindAsync(id);
        }

        public async Task AddAsync(Persona persona)
        {
            await _context.Personas.AddAsync(persona);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Persona persona)
        {
            _context.Personas.Update(persona);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var persona = await GetByIdAsync(id);
            if (persona != null)
            {
                _context.Personas.Remove(persona);
                await _context.SaveChangesAsync();
            }




        }
    }
}
