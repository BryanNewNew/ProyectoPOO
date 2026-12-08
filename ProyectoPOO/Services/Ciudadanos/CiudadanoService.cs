using Microsoft.EntityFrameworkCore;
using ProyectoPOO.Constants;
using ProyectoPOO.Database;
using ProyectoPOO.Dtos.Common;
using ProyectoPOO.Dtos.Ciudadanos;
using ProyectoPOO.Entities;
using ProyectoPOO.Mappers;
using ProyectoPOO.Exceptions;

namespace ProyectoPOO.Services.Ciudadanos
{
    public class CiudadanoService : ICiudadanoService
    {
        private readonly ReportesDbContext _context;
        private readonly int PAGE_SIZE;
        private readonly int PAGE_SIZE_LIMIT;

        public CiudadanoService(
            ReportesDbContext context,
            IConfiguration configuration)
        {
            _context = context;

            PAGE_SIZE = configuration.GetValue<int>("PageSize");

            PAGE_SIZE_LIMIT = configuration.GetValue<int>(
                "PageSizeLimit");
        }

        // Obtener ciudadanos mediante paginacion.
        public async Task<ResponseDto<PageDto<List<CiudadanoDto>>>> GetPageAsync(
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

            IQueryable<CiudadanoEntity> query = _context.Ciudadanos;

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(e =>
                    (e.Nombre + " " + e.Correo)
                    .Contains(searchTerm));
            }

            int totalItems = await query.CountAsync();

            var ciudadanosEntity = await query
                .OrderBy(e => e.Nombre)
                .ThenBy(e => e.Id)
                .Skip(startIndex)
                .Take(pageSize)
                .ToListAsync();

            return new ResponseDto<PageDto<List<CiudadanoDto>>>
            {
                StatusCode = HttpStatusCodeConstant.OK,
                Status = true,
                Message = ResponseMessageConstant.REGISTERS_FOUND,

                Data = new PageDto<List<CiudadanoDto>>
                {
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalItems = totalItems,

                    TotalPages = (int)Math.Ceiling(
                        (double)totalItems / pageSize),

                    HasNextPage = page < (int)Math.Ceiling(
                        (double)totalItems / pageSize),

                    HasPreviousPage = page > 1,

                    Items = CiudadanoMapper.ListEntityToListDto(
                        ciudadanosEntity)
                }
            };
        }

        // Buscar un ciudadano por su identificador.
        public async Task<ResponseDto<CiudadanoOneDto>> GetOneByIdAsync(
            Guid id)
        {
            var entity = await _context.Ciudadanos
                .FirstOrDefaultAsync(e => e.Id == id);

            if (entity is null)
            {
                return new ResponseDto<CiudadanoOneDto>
                {
                    StatusCode = HttpStatusCodeConstant.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.NOT_FOUND
                };
            }

            return new ResponseDto<CiudadanoOneDto>
            {
                StatusCode = HttpStatusCodeConstant.OK,
                Status = true,
                Message = ResponseMessageConstant.FOUND,
                Data = CiudadanoMapper.EntityToOneDto(entity)
            };
        }

        // Registrar un nuevo ciudadano.
        public async Task<ResponseDto<CiudadanoActionResponseDto>> CreateAsync(
            CiudadanoCreateDto dto)
        {
            var entity = CiudadanoMapper.CreateDtoToEntity(dto);

            _context.Ciudadanos.Add(entity);

            await _context.SaveChangesAsync();

            return new ResponseDto<CiudadanoActionResponseDto>
            {
                StatusCode = HttpStatusCodeConstant.CREATED,
                Status = true,
                Message = ResponseMessageConstant.CREATED,

                Data = CiudadanoMapper.EntityToActionResponseDto(
                    entity)
            };
        }

        // Editar los datos de un ciudadano.
        public async Task<ResponseDto<CiudadanoActionResponseDto>> EditAsync(
            Guid id, CiudadanoEditDto dto)
        {
            var entity = await _context.Ciudadanos
                .FirstOrDefaultAsync(e => e.Id == id);

            if (entity is null)
            {
                return new ResponseDto<CiudadanoActionResponseDto>
                {
                    StatusCode = HttpStatusCodeConstant.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.NOT_FOUND
                };
            }

            var entityToUpdate = CiudadanoMapper.EditDtoToEntity(
                dto, entity);

            _context.Ciudadanos.Update(entityToUpdate);

            await _context.SaveChangesAsync();

            return new ResponseDto<CiudadanoActionResponseDto>
            {
                StatusCode = HttpStatusCodeConstant.OK,
                Status = true,
                Message = ResponseMessageConstant.UPDATED,

                Data = CiudadanoMapper.EntityToActionResponseDto(
                    entityToUpdate)
            };
        }

        // Eliminar un ciudadano.
        public async Task<ResponseDto<CiudadanoActionResponseDto>> DeleteAsync(
            Guid id)
        {
            var entity = await _context.Ciudadanos
                .FirstOrDefaultAsync(e => e.Id == id);

            if (entity is null)
            {
                return new ResponseDto<CiudadanoActionResponseDto>
                {
                    StatusCode = HttpStatusCodeConstant.NOT_FOUND,
                    Status = false,
                    Message = ResponseMessageConstant.NOT_FOUND
                };
            }

            // Evitar eliminar ciudadanos con reportes asociados.
            if (await _context.Reportes.AnyAsync(
                r => r.CiudadanoId == id))
            {
                throw new ConflictException(
                    "No se puede eliminar un ciudadano con reportes asociados.");
            }

            _context.Ciudadanos.Remove(entity);

            await _context.SaveChangesAsync();

            return new ResponseDto<CiudadanoActionResponseDto>
            {
                StatusCode = HttpStatusCodeConstant.OK,
                Status = true,
                Message = ResponseMessageConstant.DELETED,

                Data = CiudadanoMapper.EntityToActionResponseDto(
                    entity)
            };
        }
    }
}