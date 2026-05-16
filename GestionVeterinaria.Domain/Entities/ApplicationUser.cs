

using Microsoft.AspNetCore.Identity;

namespace GestionVeterinaria.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {

        public string NombreCompleto { get; set; } = null!;


    }
}
