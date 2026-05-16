

namespace GestionVeterinaria.Application.DTOs.CitaVeterinaria
{
    public class CitaCrearDto
    {

        public DateTime Fecha { get; set; }
        public string Motivo { get; set; } = null!;
        public int MascotaId { get; set; }
        public string IdVeter { get; set; } = null!; // El ID del User que atiende
        public int? MedicamentoId { get; set; } // Opcional



    }
}
