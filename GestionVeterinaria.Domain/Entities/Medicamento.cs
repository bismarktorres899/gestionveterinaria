
namespace GestionVeterinaria.Domain.Entities
{
    public class Medicamento

    {

        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Marca { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public decimal Precio { get; set; }


        // Colección de citas donde se ha usado este medicamento
        public virtual ICollection<CitaVeterinaria> Citas { get; set; } = new List<CitaVeterinaria>();
        public string? UrlImagen { get; set; }



        public string Estado { get; set; } = string.Empty;

    }
}
