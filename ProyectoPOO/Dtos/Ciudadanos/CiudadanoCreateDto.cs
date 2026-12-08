using System.ComponentModel.DataAnnotations;

namespace ProyectoPOO.Dtos.Ciudadanos
{
    public class CiudadanoCreateDto
    {
        [Required, StringLength(120)]
        public string? Nombre { get; set; }

        [Required, EmailAddress, StringLength(150)]
        public string? Correo { get; set; }

        [Required, Phone, StringLength(25)]
        public string? Telefono { get; set; }
    }
}