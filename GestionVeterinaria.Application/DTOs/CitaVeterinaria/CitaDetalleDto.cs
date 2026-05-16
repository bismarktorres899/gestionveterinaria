

namespace GestionVeterinaria.Application.DTOs.CitaVeterinaria
{
    public class CitaDetalleDto
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Motivo { get; set; } = null!;
        public string Estado { get; set; } = null!;
        public string NombreMascota { get; set; } = null!;
        public string NombreDueño { get; set; } = null!; // Viene de Mascota.Persona
        public string NombreVeterinario { get; set; } = null!;
        public string? MedicamentoNombre { get; set; }



    }
}
