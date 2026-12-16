using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Biblioteca360.Servicios
{
    public class ExportacionServicio
    {
        public async Task ExportarLibrosAsync(string ruta)
        {
            var servicio = new LibroServicio();

            var libros = servicio.ObtenerTodos();

            string json = JsonSerializer.Serialize(
                libros,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            await File.WriteAllTextAsync(ruta, json);
        }
    }
}
