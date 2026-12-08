using ProyectoPOO.Dtos.Common;
using ProyectoPOO.Dtos.Ciudadanos;

namespace ProyectoPOO.Services.Ciudadanos
{
    public interface ICiudadanoService
    {
        Task<ResponseDto<PageDto<List<CiudadanoDto>>>> GetPageAsync(
            string searchTerm = "", int page = 1, int pageSize = 10);

        Task<ResponseDto<CiudadanoOneDto>> GetOneByIdAsync(Guid id);

        Task<ResponseDto<CiudadanoActionResponseDto>> CreateAsync(
            CiudadanoCreateDto dto);

        Task<ResponseDto<CiudadanoActionResponseDto>> EditAsync(
            Guid id, CiudadanoEditDto dto);

        Task<ResponseDto<CiudadanoActionResponseDto>> DeleteAsync(
            Guid id);
    }
}