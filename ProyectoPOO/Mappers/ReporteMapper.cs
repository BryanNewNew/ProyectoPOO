using ProyectoPOO.Dtos.Reportes;
using ProyectoPOO.Entities;

namespace ProyectoPOO.Mappers
{
    public static class ReporteMapper
    {
        // Convierte una entidad Reporte en un DTO de consulta.
        public static ReporteOneDto EntityToOneDto(
            ReporteEntity entity)
        {
            return new ReporteOneDto
            {
                Id = entity.Id,
                Titulo = entity.Titulo,
                Descripcion = entity.Descripcion,
                Ubicacion = entity.Ubicacion,
                CategoriaId = entity.CategoriaId,
                CiudadanoId = entity.CiudadanoId,
                FechaReporte = entity.FechaReporte,
                Estado = entity.Estado
            };
        }

        // Convierte el DTO de creacion en una entidad.
        public static ReporteEntity CreateDtoToEntity(
            ReporteCreateDto dto)
        {
            return new ReporteEntity
            {
                Id = Guid.NewGuid(),
                Titulo = dto.Titulo,
                Descripcion = dto.Descripcion,
                Ubicacion = dto.Ubicacion,
                CategoriaId = dto.CategoriaId,
                CiudadanoId = dto.CiudadanoId,
                CreatedDate = DateTime.Now,
                UpdatedDate = DateTime.Now
            };
        }

        // Actualiza la informacion de un reporte existente.
        public static ReporteEntity EditDtoToEntity(
            ReporteEditDto dto, ReporteEntity entity)
        {
            entity.Titulo = dto.Titulo;
            entity.Descripcion = dto.Descripcion;
            entity.Ubicacion = dto.Ubicacion;
            entity.CategoriaId = dto.CategoriaId;
            entity.CiudadanoId = dto.CiudadanoId;
            entity.Estado = dto.Estado;
            entity.UpdatedDate = DateTime.Now;

            return entity;
        }

        // Devuelve el identificador del reporte.
        public static ReporteActionResponseDto EntityToActionResponseDto(
            ReporteEntity entity)
        {
            return new ReporteActionResponseDto
            {
                Id = entity.Id
            };
        }

        // Convierte una lista de reportes en una lista de DTOs.
        public static List<ReporteDto> ListEntityToListDto(
            List<ReporteEntity> entities)
        {
            return entities
                .Select(e => (ReporteDto)EntityToOneDto(e))
                .ToList();
        }
    }
}