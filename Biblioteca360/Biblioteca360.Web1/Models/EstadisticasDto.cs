namespace Biblioteca360.Web1.Models
{
    public record EstadisticasDto
    (
        int TotalLibros,
        int Disponibles,
        int PrestamosActivos,
        int SociosActivos,
        int Vencidos
    );    
}
