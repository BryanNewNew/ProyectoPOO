using Microsoft.EntityFrameworkCore;
using ProyectoPOO.Constants;
using ProyectoPOO.Database;
using ProyectoPOO.Dtos.Common;
using ProyectoPOO.Dtos.Reportes;
using ProyectoPOO.Entities;
using ProyectoPOO.Mappers;
using ProyectoPOO.Exceptions;

namespace ProyectoPOO.Services.Reportes
{
    public class ReporteService : IReporteService
    {
        private readonly ReportesDbContext _context;
        private readonly int PAGE_SIZE;
        private readonly int PAGE_SIZE_LIMIT;

        public ReporteService(
            ReportesDbContext context,
            IConfiguration configuration)
        {
            _context = context;

            PAGE_SIZE = configuration.GetValue<int>("PageSize");

            PAGE_SIZE_LIMIT = configuration.GetValue<int>(
                "PageSizeLimit");
        }

        // Obtener los reportes mediante paginacion.
        public async Task<ResponseDto<PageDto<List<ReporteDto>>>> GetPageAsync(
            string searchTerm = "", int page = 1, int pageSize = 10)
        {
            page = Math.Max(1, page);
            pageSize = Math.Max(0, pageSize);

            pageSize = pageSize <= 0 ? PAGE_SIZE : pageSize;

            pageSize = pageSize > PAGE_SIZE_LIMIT
                ? PAGE_SIZE_LIMIT
                : pageSize;

            int startIndex = (int)Math.Min(
                int.MaxValue, (long)(page - 1) * pageSize);

            IQueryable<ReporteEntity> query = _context.Reportes;

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(e =>
                    (e.Titulo + " " + e.Descripcion + " " + e.Ubicacion)
                    .Contains(searchTerm));
            }

            int totalItems = await query.CountAsync();

            var reportesEntity = await query
                .OrderBy(e => e.Titulo)
                .ThenBy(e => e.Id)
                .Skip(startIndex)
                .Take(pageSize)
                .ToListAsync();

            return new ResponseDto<PageDto<List<ReporteDto>>>
            {
                StatusCode = HttpStatusCodeConstant.OK,
                Status = true,
                Message = ResponseMessageConstant.REGISTERS_FOUND,

                Data = new PageDto<List<ReporteDto>>
                {
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalItems = totalItems,

                    TotalPages = (int)Math.Ceiling(
                        (double)totalItems / pageSize),

                    HasNextPage = page < (int)Math.Ceiling(
                        (double)totalItems / pageSize),

                    HasPreviousPage = page > 1,

                    Items = ReporteMapper.ListEntityToListDto(
                        reportesEntity)
                }
            };
        }

        // Consultar un reporte mediante su identificador.
        public async Task<ResponseDto<ReporteOneDto>> GetOneByIdAsync(
            Guid id)
        {
            var entity = await _context.Reportes
                .FirstOrDefaultAsync(e => e.Id == id);

            if (entity is null)
            {
                return new ResponseDto<ReporteOneDto>
                {
                    StatusCode = HttpStatusCodeConstant.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.NOT_FOUND
                };
            }

            return new ResponseDto<ReporteOneDto>
            {
                StatusCode = HttpStatusCodeConstant.OK,
                Status = true,
                Message = ResponseMessageConstant.FOUND,
                Data = ReporteMapper.EntityToOneDto(entity)
            };
        }

        // Crear un nuevo reporte.
        public async Task<ResponseDto<ReporteActionResponseDto>> CreateAsync(
            ReporteCreateDto dto)
        {
            // Verificar que la categoria y el ciudadano existan.
            if (!await _context.Categorias.AnyAsync(
                    e => e.Id == dto.CategoriaId) ||
                !await _context.Ciudadanos.AnyAsync(
                    e => e.Id == dto.CiudadanoId))
            {
                throw new BadRequestException(
                    "La categoría o el ciudadano no existe.");
            }

            var entity = ReporteMapper.CreateDtoToEntity(dto);

            _context.Reportes.Add(entity);

            await _context.SaveChangesAsync();

            return new ResponseDto<ReporteActionResponseDto>
            {
                StatusCode = HttpStatusCodeConstant.CREATED,
                Status = true,
                Message = ResponseMessageConstant.CREATED,

                Data = ReporteMapper.EntityToActionResponseDto(
                    entity)
            };
        }

        // Actualizar un reporte existente.
        public async Task<ResponseDto<ReporteActionResponseDto>> EditAsync(
            Guid id, ReporteEditDto dto)
        {
            var entity = await _context.Reportes
                .FirstOrDefaultAsync(e => e.Id == id);

            if (entity is null)
            {
                return new ResponseDto<ReporteActionResponseDto>
                {
                    StatusCode = HttpStatusCodeConstant.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.NOT_FOUND
                };
            }

            // Validar las relaciones antes de actualizar.
            if (!await _context.Categorias.AnyAsync(
                    e => e.Id == dto.CategoriaId) ||
                !await _context.Ciudadanos.AnyAsync(
                    e => e.Id == dto.CiudadanoId))
            {
                throw new BadRequestException(
                    "La categoría o el ciudadano no existe.");
            }

            var entityToUpdate = ReporteMapper.EditDtoToEntity(
                dto, entity);

            _context.Reportes.Update(entityToUpdate);

            await _context.SaveChangesAsync();

            return new ResponseDto<ReporteActionResponseDto>
            {
                StatusCode = HttpStatusCodeConstant.OK,
                Status = true,
                Message = ResponseMessageConstant.UPDATED,

                Data = ReporteMapper.EntityToActionResponseDto(
                    entityToUpdate)
            };
        }

        // Eliminar un reporte.
        public async Task<ResponseDto<ReporteActionResponseDto>> DeleteAsync(
            Guid id)
        {
            var entity = await _context.Reportes
                .FirstOrDefaultAsync(e => e.Id == id);

            if (entity is null)
            {
                return new ResponseDto<ReporteActionResponseDto>
                {
                    StatusCode = HttpStatusCodeConstant.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.NOT_FOUND
                };
            }

            _context.Reportes.Remove(entity);

            await _context.SaveChangesAsync();

            return new ResponseDto<ReporteActionResponseDto>
            {
                StatusCode = HttpStatusCodeConstant.OK,
                Status = true,
                Message = ResponseMessageConstant.DELETED,

                Data = ReporteMapper.EntityToActionResponseDto(
                    entity)
            };
        }
    }
}