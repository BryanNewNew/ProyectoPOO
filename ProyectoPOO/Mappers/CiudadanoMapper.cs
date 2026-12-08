using ProyectoPOO.Dtos.Ciudadanos;
using ProyectoPOO.Entities;

namespace ProyectoPOO.Mappers
{
    public static class CiudadanoMapper
    {
        // Convierte una entidad Ciudadano en un DTO de consulta.
        public static CiudadanoOneDto EntityToOneDto(
            CiudadanoEntity entity)
        {
            return new CiudadanoOneDto
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                Correo = entity.Correo,
                Telefono = entity.Telefono
            };
        }

        // Convierte el DTO de creacion en una entidad.
        public static CiudadanoEntity CreateDtoToEntity(
            CiudadanoCreateDto dto)
        {
            return new CiudadanoEntity
            {
                Id = Guid.NewGuid(),
                Nombre = dto.Nombre,
                Correo = dto.Correo,
                Telefono = dto.Telefono,
                CreatedDate = DateTime.Now,
                UpdatedDate = DateTime.Now
            };
        }

        // Actualiza los datos de un ciudadano existente.
        public static CiudadanoEntity EditDtoToEntity(
            CiudadanoEditDto dto, CiudadanoEntity entity)
        {
            entity.Nombre = dto.Nombre;
            entity.Correo = dto.Correo;
            entity.Telefono = dto.Telefono;
            entity.UpdatedDate = DateTime.Now;

            return entity;
        }

        // Devuelve el identificador del ciudadano.
        public static CiudadanoActionResponseDto EntityToActionResponseDto(
            CiudadanoEntity entity)
        {
            return new CiudadanoActionResponseDto
            {
                Id = entity.Id
            };
        }

        // Convierte una lista de entidades en una lista de DTOs.
        public static List<CiudadanoDto> ListEntityToListDto(
            List<CiudadanoEntity> entities)
        {
            return entities
                .Select(e => (CiudadanoDto)EntityToOneDto(e))
                .ToList();
        }
    }
}