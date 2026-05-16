
namespace GestionVeterinaria.Application.DTOs.Medicamento
{
    public class MedicamentoCrearDto
    {
        public string Nombre { get; set; } = null!;
        public string Marca { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public decimal Precio { get; set; }


        public string Estado { get; set; } = "Activo";
    }
}
