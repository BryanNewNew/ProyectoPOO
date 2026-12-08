using ProyectoPOO.Enums;

namespace ProyectoPOO.Dtos.Reportes
{
    public class ReporteDto
    {
        public Guid Id { get; set; }

        public string? Titulo { get; set; }

        public string? Descripcion { get; set; }

        public string? Ubicacion { get; set; }

        public Guid CategoriaId { get; set; }

        public Guid CiudadanoId { get; set; }

        public DateTime FechaReporte { get; set; }

        public EstadoReporte Estado { get; set; }
    }
}