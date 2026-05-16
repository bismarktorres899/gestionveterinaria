

namespace GestionVeterinaria.Domain.Entities
{
    public class CitaVeterinaria
    {
        public int Id { get; set; } // El Id que tienes arriba
        public DateTime Fecha { get; set; } // El campo Fecha
        public string Motivo { get; set; } = null!; // El campo Motivo
        public string Estado { get; set; } = "Pendiente"; // El campo Estado

        // "Mascota_Id"
        public int MascotaId { get; set; }
        public virtual Mascota Mascota { get; set; } = null!;

  
        public string IdVeter { get; set; } = null!;
        public virtual ApplicationUser Veterinario { get; set; } = null!;


        // ID del medicamento (opcional, por si la cita no lleva medicina)
        public int? MedicamentoId { get; set; }

        // Propiedad de navegación para acceder a los datos del medicamento
        public virtual Medicamento Medicamento { get; set; } = null!;




    }
}
