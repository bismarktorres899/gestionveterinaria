

using GestionVeterinaria.Application.DTOs.Categoria;

namespace GestionVeterinaria.Application.Interface.Service
{
    public interface ICategoriaService
    {
        Task<IEnumerable<CategoriaDto>> ListarCategorias();
        Task GuardarCategoria(CategoriaDto categoriaDto);


    }
}
