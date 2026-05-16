

namespace GestionVeterinaria.Application.Response
{
    public class RespuestaPaginada<T> 
    {


        // La lista de elementos que se mostrarán en la página actual
        public IEnumerable<T> Elementos { get; set; } = Enumerable.Empty<T>();

        public int TotalPaginas { get; set; }
        public int NumeroPagina { get; set; }
        public int TotalElementos { get; set; }
        public int TamanoPagina { get; set; }

        // Constructor para inicializar los datos y calcular las páginas
        public RespuestaPaginada(IEnumerable<T> elementos, int totalElementos, int numeroPagina, int tamanoPagina)
        {
            Elementos = elementos;
            TotalElementos = totalElementos;

            // Validación para que la página no sea menor a 1
            NumeroPagina = numeroPagina < 1 ? 1 : numeroPagina;

            // Validación para que el tamaño de página no sea menor a 1 (el profe usa 10 por defecto)
            TamanoPagina = tamanoPagina < 1 ? 10 : tamanoPagina;

            // Fórmula matemática para calcular el total de páginas
            TotalPaginas = (int)Math.Ceiling(totalElementos / (double)TamanoPagina);






        }
    }
}