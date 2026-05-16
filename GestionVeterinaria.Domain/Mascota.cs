

using GestionVeterinaria.Domain.Entities;

namespace GestionVeterinaria.Domain
{
    public class Mascota
    {

        public int Id { get; set; } 
        public string Nombre { get; set; } = null!;
        public string Especie { get; set; } = null!;
        public string Raza { get; set; } = null!;   
        public int Edad { get; set; }   

        // El "Dueño_Id" que dibujaste (Relación con Persona)
        public int PersonaId { get; set; }
        public Persona Persona { get; set; } = null!;


 


    }
}
