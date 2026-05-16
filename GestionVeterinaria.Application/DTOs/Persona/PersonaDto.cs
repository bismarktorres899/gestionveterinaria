

namespace GestionVeterinaria.Application.DTOs.Persona
{
    public class PersonaDto
    {

        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Direccion { get; set; } = null!;
        public int CategoriaId { get; set; }

    }
}
