using ProyectoPOO.Dtos.Categorias;
using ProyectoPOO.Entities;

namespace ReportesCiudadanos.API.Mappers
{
    public static class CategoriaMapper
    {
        // Convierte una entidad en un DTO de consulta.
        public static CategoriaOneDto EntityToOneDto(
            CategoriaEntity entity)
        {
            return new CategoriaOneDto
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                Descripcion = entity.Descripcion
            };
        }

        // Convierte el DTO de creacion en una entidad.
        public static CategoriaEntity CreateDtoToEntity(
            CategoriaCreateDto dto)
        {
            return new CategoriaEntity
            {
                Id = Guid.NewGuid(),
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                CreatedDate = DateTime.Now,
                UpdatedDate = DateTime.Now
            };
        }

        // Actualiza los datos de una entidad existente.
        public static CategoriaEntity EditDtoToEntity(
            CategoriaEditDto dto, CategoriaEntity entity)
        {
            entity.Nombre = dto.Nombre;
            entity.Descripcion = dto.Descripcion;
            entity.UpdatedDate = DateTime.Now;

            return entity;
        }

        // Devuelve el identificador del registro.
        public static CategoriaActionResponseDto EntityToActionResponseDto(
            CategoriaEntity entity)
        {
            return new CategoriaActionResponseDto
            {
                Id = entity.Id
            };
        }

        // Convierte una lista de entidades en una lista de DTOs.
        public static List<CategoriaDto> ListEntityToListDto(
            List<CategoriaEntity> entities)
        {
            return entities
                .Select(e => (CategoriaDto)EntityToOneDto(e))
                .ToList();
        }
    }
}