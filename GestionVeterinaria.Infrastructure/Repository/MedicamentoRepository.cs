
using GestionVeterinaria.Application.Interface.Repository;
using GestionVeterinaria.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using GestionVeterinaria.Infrastructure.Data;

namespace GestionVeterinaria.Infrastructure.Repository
{
    public class MedicamentoRepository : IMedicamentoRepository
    {

        private readonly ApplicationDbContext _context;

        public MedicamentoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task ActualizarAsync(Medicamento medicamento)
        {
            _context.Medicamentos.Update(medicamento);
            await _context.SaveChangesAsync();

        }

        public async Task<IEnumerable<Medicamento>> BuscarMedicamentosAsync(string valor, int pagina, int tamano)
        {
            var query = _context.Medicamentos.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda = valor.Trim().ToLower();
                query = query.Where(m => m.Nombre.ToLower().Contains(busqueda) ||
                                         m.Marca.ToLower().Contains(busqueda));
            }

            return await query
                .OrderBy(m => m.Nombre)
                .Skip((pagina - 1) * tamano)
                .Take(tamano)
                .ToListAsync();
        }

        public async Task CambiarEstadoAsync(Medicamento medicamento)
        {
            _context.Medicamentos.Update(medicamento);
            await _context.SaveChangesAsync();
        }

        public async Task<int> ContarAsync()
        {
            return await _context.Medicamentos.CountAsync();
        }

        public async Task<int> ContarBusquedaAsync(string valor)
        {
            var busqueda = valor.Trim().ToLower();
            return await _context.Medicamentos
                .CountAsync(m => m.Nombre.ToLower().Contains(busqueda) ||
                                 m.Marca.ToLower().Contains(busqueda));
        }


        public async Task CrearAsync(Medicamento medicamento)
        {
            await _context.Medicamentos.AddAsync(medicamento);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExisteNombreAsync(string nombre)
        {
            return await _context.Medicamentos
                .AnyAsync(m => m.Nombre.ToLower() == nombre.ToLower());
        }



        public async Task<Medicamento?> ObtenerPorIdAsync(int id)
        {
            return await _context.Medicamentos
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<Medicamento>> ObtenerMedicamentosAsync(int pagina, int tamano)
        {
            return await _context.Medicamentos
                .AsNoTracking()
                .OrderBy(m => m.Nombre)
                .Skip((pagina - 1) * tamano)
                .Take(tamano)
                .ToListAsync();
        }

        // Aquí es donde luego programaremos cada método (Obtener, Crear, etc.)
    }





}
