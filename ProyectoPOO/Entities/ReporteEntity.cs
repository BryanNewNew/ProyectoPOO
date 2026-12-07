using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ProyectoPOO.Enums;

namespace ProyectoPOO.Entities
{
    [Table("reportes")]
    public class ReporteEntity : BaseEntity
    {
        [Required]
        [Column("titulo")]
        public string? Titulo { get; set; }

        [Required]
        [Column("descripcion")]
        public string? Descripcion { get; set; }

        [Required]
        [Column("ubicacion")]
        public string? Ubicacion { get; set; }

        [Column("categoria_id")]
        public Guid CategoriaId { get; set; }

        [Column("ciudadano_id")]
        public Guid CiudadanoId { get; set; }

        [Column("fecha_reporte")]
        public DateTime FechaReporte { get; set; } = DateTime.Now;

        [Column("estado")]
        public EstadoReporte Estado { get; set; } = EstadoReporte.Pendiente;

        // Relaciones con las entidades Categoria y Ciudadano.
        public CategoriaEntity Categoria { get; set; } = null!;

        public CiudadanoEntity Ciudadano { get; set; } = null!;
    }
}