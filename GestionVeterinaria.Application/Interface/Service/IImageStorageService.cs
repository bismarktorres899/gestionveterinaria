

namespace GestionVeterinaria.Application.Interface.Service
{
    public interface IImageStorageService
    {

        // Para cuando quieras quitar la foto de una mascota o veterinario
        Task EliminarImagenAsync(string imageUrl);
       

        // Para subir la foto de la mascota. Devuelve la URL de la imagen ya subida.
        Task<string> SubirImagenAsync(Stream fileStream, string fileName, string contentType, string folder);

    }
}
