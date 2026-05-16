using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionVeterinaria.Application.DTOs.Mascota
{
    public class MascotaCrearDto
    {

        // No ponemos Id aquí
        public string Nombre { get; set; } = null!;
        public string Especie { get; set; } = null!;
        public string Raza { get; set; } = null!;
        public int Edad { get; set; }
        public int PersonaId { get; set; } // Necesitamos saber de quién es la mascota



    }
}
