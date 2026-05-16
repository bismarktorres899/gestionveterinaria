

using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using GestionVeterinaria.Application.Interface.Service;

namespace GestionVeterinaria.Infrastructure.Service
{
    public class ClodinaryImageStorageService : IImageStorageService
    {

        private readonly Cloudinary _cloudinary;

        // El constructor recibe el objeto Cloudinary ya configurado
        public ClodinaryImageStorageService(Cloudinary cloudinary)
        {
            _cloudinary = cloudinary;
        }

        public async Task EliminarImagenAsync(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl)) return;

            // Esta es la lógica que ves en la imagen para sacar el ID de la foto de la URL
            var uri = new Uri(imageUrl);
            var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
            var publicId = string.Join("/", segments.Skip(segments.Length - 2));
            publicId = Path.Combine(Path.GetDirectoryName(publicId) ?? string.Empty, Path.GetFileNameWithoutExtension(publicId)).Replace("\\", "/");

            var deletionParams = new DeletionParams(publicId)
            {
                ResourceType = ResourceType.Image
            };

            var result = await _cloudinary.DestroyAsync(deletionParams);

            if (result.Result != "ok" && result.Result != "not found")
            {
                throw new InvalidOperationException($"No se pudo eliminar la imagen: {result.Result}");
            }
        }




        public async Task<string> SubirImagenAsync(Stream fileStream, string fileName, string contentType, string folder)
        {
            var uploadParams = new ImageUploadParams()
            {
                File = new FileDescription(fileName, fileStream),
                Folder = folder, // Aquí usarás "Mascotas" o "Veterinarios"
                DisplayName = fileName
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);

            if (uploadResult.Error != null)
            {
                throw new Exception(uploadResult.Error.Message);
            }

            return uploadResult.SecureUrl.ToString();
        }


    }
}
