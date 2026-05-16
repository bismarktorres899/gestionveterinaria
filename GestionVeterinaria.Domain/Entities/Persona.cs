

namespace GestionVeterinaria.Domain.Entities
{
    public class Persona
    {

        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Direccion { get; set; } = null!;

        // Relación con Categoría (la que ya tienes creada)
        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; } = null!;







    }
}
