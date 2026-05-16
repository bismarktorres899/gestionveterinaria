using System.ComponentModel.DataAnnotations;

namespace GestionVeterinaria.Api.Request
{
    public class MedicamentoEditarRequest
    {



        [Required(ErrorMessage = "El ID es obligatorio para poder editar")]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del medicamento es obligatorio")]
        public string Nombre { get; set; } = null!;

        [Required(ErrorMessage = "La marca es obligatoria")]
        public string Marca { get; set; } = null!;

        [Required(ErrorMessage = "Debes agregar una descripción")]
        public string Descripcion { get; set; } = null!;

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Precio { get; set; }




    }
}
