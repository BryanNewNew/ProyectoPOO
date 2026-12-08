using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using ProyectoPOO.Enums;

namespace ProyectoPOO.Dtos.Reportes
{
    public class ReporteEditDto
    {
        [Required, StringLength(150)]
        public string? Titulo { get; set; }

        [Required, StringLength(1000)]
        public string? Descripcion { get; set; }

        [Required, StringLength(250)]
        public string? Ubicacion { get; set; }

        public Guid CategoriaId { get; set; }

        public Guid CiudadanoId { get; set; }

        [JsonRequired]
        [EnumDataType(typeof(EstadoReporte))]
        public EstadoReporte Estado { get; set; }
    }
}