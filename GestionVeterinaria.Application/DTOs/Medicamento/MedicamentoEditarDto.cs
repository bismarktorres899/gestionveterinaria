

namespace GestionVeterinaria.Application.DTOs.Medicamento
{
    public class MedicamentoEditarDto
    {


        public int Id { get; set; } // Obligatorio para saber qué registro editar
        public string Nombre { get; set; } = null!;
        public string Marca { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public decimal Precio { get; set; }


    }
}
