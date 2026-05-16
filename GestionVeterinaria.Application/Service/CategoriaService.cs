
using GestionVeterinaria.Application.DTOs.Categoria;
using GestionVeterinaria.Application.Interface.Repository;
using GestionVeterinaria.Application.Interface.Service;
using GestionVeterinaria.Domain.Entities;

namespace GestionVeterinaria.Application.Service
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _repository;

        public CategoriaService(ICategoriaRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<CategoriaDto>> ListarCategorias()
        {
            var categorias = await _repository.GetAllAsync();
            // Mapeo manual de Entidad a DTO
            return categorias.Select(c => new CategoriaDto
            {
                Id = c.Id,
                Nombre = c.Nombre
            });
        }

        public async Task GuardarCategoria(CategoriaDto categoriaDto)
        {
            var categoria = new Categoria
            {
                Nombre = categoriaDto.Nombre
            };
            await _repository.AddAsync(categoria);
        }
    }


}

