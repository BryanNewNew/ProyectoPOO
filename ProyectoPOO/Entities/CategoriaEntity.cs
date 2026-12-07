using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoPOO.Entities
{
    [Table("categorias")]
    public class CategoriaEntity : BaseEntity
    {
        [Required]
        [Column("nombre")]
        public string? Nombre { get; set; }

        [Required]
        [Column("descripcion")]
        public string? Descripcion { get; set; }
    }
}