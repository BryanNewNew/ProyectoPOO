using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoPOO.Entities
{
    [Table("ciudadanos")]
    public class CiudadanoEntity : BaseEntity
    {
        [Required]
        [Column("nombre")]
        public string? Nombre { get; set; }

        [Required]
        [Column("correo")]
        public string? Correo { get; set; }

        [Required]
        [Column("telefono")]
        public string? Telefono { get; set; }

         // Un ciudadano puede realizar varios reportes.
        public ICollection<ReporteEntity> Reportes { get; set; } = new List<ReporteEntity>();
    }
}