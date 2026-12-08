using Microsoft.EntityFrameworkCore;
using ProyectoPOO.Constants;
using ProyectoPOO.Database;
using ProyectoPOO.Dtos.Common;
using ProyectoPOO.Dtos.Categorias;
using ProyectoPOO.Entities;
using ProyectoPOO.Mappers;
using ProyectoPOO.Exceptions;

namespace ReportesCiudadanos.API.Services.Categorias
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ReportesDbContext _context;
        private readonly int PAGE_SIZE;
        private readonly int PAGE_SIZE_LIMIT;

        public CategoriaService(
            ReportesDbContext context,
            IConfiguration configuration)
        {
            _context = context;

            PAGE_SIZE = configuration.GetValue<int>("PageSize");

            PAGE_SIZE_LIMIT = configuration.GetValue<int>(
                "PageSizeLimit");
        }

        // Obtener las categorias mediante paginacion.
        public async Task<ResponseDto<PageDto<List<CategoriaDto>>>> GetPageAsync(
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

            IQueryable<CategoriaEntity> query = _context.Categorias;

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(e =>
                    (e.Nombre + " " + e.Descripcion)
                    .Contains(searchTerm));
            }

            int totalItems = await query.CountAsync();

            var categoriasEntity = await query
                .OrderBy(e => e.Nombre)
                .ThenBy(e => e.Id)
                .Skip(startIndex)
                .Take(pageSize)
                .ToListAsync();

            return new ResponseDto<PageDto<List<CategoriaDto>>>
            {
                StatusCode = HttpStatusCodeConstant.OK,
                Status = true,
                Message = ResponseMessageConstant.REGISTERS_FOUND,

                Data = new PageDto<List<CategoriaDto>>
                {
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalItems = totalItems,

                    TotalPages = (int)Math.Ceiling(
                        (double)totalItems / pageSize),

                    HasNextPage = page < (int)Math.Ceiling(
                        (double)totalItems / pageSize),

                    HasPreviousPage = page > 1,

                    Items = CategoriaMapper.ListEntityToListDto(
                        categoriasEntity)
                }
            };
        }

        // Buscar una categoria por su identificador.
        public async Task<ResponseDto<CategoriaOneDto>> GetOneByIdAsync(
            Guid id)
        {
            var entity = await _context.Categorias
                .FirstOrDefaultAsync(e => e.Id == id);

            if (entity is null)
            {
                return new ResponseDto<CategoriaOneDto>
                {
                    StatusCode = HttpStatusCodeConstant.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.NOT_FOUND
                };
            }

            return new ResponseDto<CategoriaOneDto>
            {
                StatusCode = HttpStatusCodeConstant.OK,
                Status = true,
                Message = ResponseMessageConstant.FOUND,
                Data = CategoriaMapper.EntityToOneDto(entity)
            };
        }

        // Crear una nueva categoria.
        public async Task<ResponseDto<CategoriaActionResponseDto>> CreateAsync(
            CategoriaCreateDto dto)
        {
            var entity = CategoriaMapper.CreateDtoToEntity(dto);

            _context.Categorias.Add(entity);

            await _context.SaveChangesAsync();

            return new ResponseDto<CategoriaActionResponseDto>
            {
                StatusCode = HttpStatusCodeConstant.CREATED,
                Status = true,
                Message = ResponseMessageConstant.CREATED,

                Data = CategoriaMapper.EntityToActionResponseDto(
                    entity)
            };
        }

        // Editar una categoria existente.
        public async Task<ResponseDto<CategoriaActionResponseDto>> EditAsync(
            Guid id, CategoriaEditDto dto)
        {
            var entity = await _context.Categorias
                .FirstOrDefaultAsync(e => e.Id == id);

            if (entity is null)
            {
                return new ResponseDto<CategoriaActionResponseDto>
                {
                    StatusCode = HttpStatusCodeConstant.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.NOT_FOUND
                };
            }

            var entityToUpdate = CategoriaMapper.EditDtoToEntity(
                dto, entity);

            _context.Categorias.Update(entityToUpdate);

            await _context.SaveChangesAsync();

            return new ResponseDto<CategoriaActionResponseDto>
            {
                StatusCode = HttpStatusCodeConstant.OK,
                Status = true,
                Message = ResponseMessageConstant.UPDATED,

                Data = CategoriaMapper.EntityToActionResponseDto(
                    entityToUpdate)
            };
        }

        // Eliminar una categoria existente.
        public async Task<ResponseDto<CategoriaActionResponseDto>> DeleteAsync(
            Guid id)
        {
            var entity = await _context.Categorias
                .FirstOrDefaultAsync(e => e.Id == id);

            if (entity is null)
            {
                return new ResponseDto<CategoriaActionResponseDto>
                {
                    StatusCode = HttpStatusCodeConstant.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.NOT_FOUND
                };
            }

            // Verificar que no tenga reportes asociados.
            if (await _context.Reportes.AnyAsync(
                r => r.CategoriaId == id))
            {
                throw new ConflictException(
                    "No se puede eliminar un registro con reportes asociados.");
            }

            _context.Categorias.Remove(entity);

            await _context.SaveChangesAsync();

            return new ResponseDto<CategoriaActionResponseDto>
            {
                StatusCode = HttpStatusCodeConstant.OK,
                Status = true,
                Message = ResponseMessageConstant.DELETED,

                Data = CategoriaMapper.EntityToActionResponseDto(
                    entity)
            };
        }
    }
}