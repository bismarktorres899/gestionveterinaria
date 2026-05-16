

using GestionVeterinaria.Application.DTOs.ApplicationUser;
using GestionVeterinaria.Application.Interface.Service;
using GestionVeterinaria.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;



namespace GestionVeterinaria.Application.Service
{
    public class UsuarioService : IUsuarioService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UsuarioService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<bool> RegistrarUsuarioAsync(UserDto dto)
        {
            var user = new ApplicationUser
            {
               
                UserName = dto.UserName,
                Email = dto.Email,
                NombreCompleto = dto.NombreCompleto // Tu campo personalizado
            };

            // Identity se encarga de la persistencia en AspNetUsers
            var result = await _userManager.CreateAsync(user, dto.Password);
            return result.Succeeded;
        }

        public async Task<IEnumerable<UserDto>> ObtenerUsuariosAsync()
        {
            var usuarios = await _userManager.Users.ToListAsync();

            return usuarios.Select(u => new UserDto
            {
                // Usamos ?? string.Empty para asegurar que nunca se asigne un nulo
                UserName = u.UserName ?? string.Empty,
                Email = u.Email ?? string.Empty,
                NombreCompleto = u.NombreCompleto ?? string.Empty
            }).ToList();
        }



    }
}
