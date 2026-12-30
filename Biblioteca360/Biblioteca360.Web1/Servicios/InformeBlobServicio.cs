using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Biblioteca360.Servicios;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Biblioteca360.Web1.Servicios
{
    public class InformeBlobServicio
    {
        private readonly BlobContainerClient contenedor;

        private readonly LibroServicio libros;

        // Constructor

        public InformeBlobServicio(
            BlobContainerClient contenedor,
            LibroServicio libros)
        {
            this.contenedor = contenedor;
            this.libros = libros;
        }

        // Generar y guardar informe

        public async Task<string> GenerarAsync(
            CancellationToken ct)
        {
            // Obtener los datos desde SQL Server

            var filas = libros.ObtenerCatalogoInforme();

            // Crear el contenido del informe

            var informe = new
            {
                generadoUtc = DateTimeOffset.UtcNow,

                libros = filas
            };

            // Convertir el informe a JSON

            var bytes = JsonSerializer.SerializeToUtf8Bytes(
                informe,
                new JsonSerializerOptions
                {
                    WriteIndented = true,

                    PropertyNamingPolicy =
                        JsonNamingPolicy.CamelCase
                });

            // Generar un nombre único

            var nombre = $"catalogo-{Guid.NewGuid():N}.json";

            // Crear el contenedor privado si no existe

            await contenedor.CreateIfNotExistsAsync(
                PublicAccessType.None,
                cancellationToken: ct);

            // Obtener la referencia del archivo

            var blob = contenedor.GetBlobClient(nombre);

            // Subir el informe

            await blob.UploadAsync(
                BinaryData.FromBytes(bytes),
                new BlobUploadOptions
                {
                    HttpHeaders = new BlobHttpHeaders
                    {
                        ContentType = "application/json"
                    }
                },
                ct);

            return nombre;
        }

        // Descargar un informe almacenado

        public async Task<byte[]> DescargarAsync(
            string nombre,
            CancellationToken ct)
        {
            // Validar el nombre del archivo

            if (string.IsNullOrWhiteSpace(nombre) ||
                !Regex.IsMatch(
                    nombre,
                    @"\Acatalogo-[0-9a-f]{32}\.json\z"))
            {
                throw new ArgumentException(
                    "Nombre de informe no válido");
            }

            // Obtener el archivo

            var blob = contenedor.GetBlobClient(nombre);

            // Descargar el contenido

            var resultado = await blob
                .DownloadContentAsync(
                    cancellationToken: ct);

            return resultado.Value.Content.ToArray();
        }
    }
}
