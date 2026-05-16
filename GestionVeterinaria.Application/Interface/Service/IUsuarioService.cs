

using GestionVeterinaria.Application.DTOs.ApplicationUser;

namespace GestionVeterinaria.Application.Interface.Service
{
    public interface IUsuarioService
    {

        Task<bool> RegistrarUsuarioAsync(UserDto userDto);
        Task<IEnumerable<UserDto>> ObtenerUsuariosAsync();
    }
}
