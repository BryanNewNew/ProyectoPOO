using System.ComponentModel.DataAnnotations;

namespace ProyectoPOO.Dtos.Categorias
{
    public class CategoriaCreateDto
    {
        [Required, StringLength(100)]
        public string? Nombre { get; set; }

        [Required, StringLength(300)]
        public string? Descripcion { get; set; }
    }
}