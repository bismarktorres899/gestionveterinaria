

namespace GestionVeterinaria.Application.DTOs.ApplicationUser
{
    public class UserDto



    {
        // Esta es la línea que debes agregar

        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        // El campo de tu entidad en image_66d962.jpg
        public string NombreCompleto { get; set; } = string.Empty;


    }
}
