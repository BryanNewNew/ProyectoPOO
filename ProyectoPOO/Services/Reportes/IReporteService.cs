
using ProyectoPOO.Dtos.Common;
using ProyectoPOO.Dtos.Reportes;

namespace ProyectoPOO.Services.Reportes
{
    public interface IReporteService
    {
        Task<ResponseDto<PageDto<List<ReporteDto>>>> GetPageAsync(
            string searchTerm = "", int page = 1, int pageSize = 10);

        Task<ResponseDto<ReporteOneDto>> GetOneByIdAsync(
            Guid id);

        Task<ResponseDto<ReporteActionResponseDto>> CreateAsync(
            ReporteCreateDto dto);

        Task<ResponseDto<ReporteActionResponseDto>> EditAsync(
            Guid id, ReporteEditDto dto);

        Task<ResponseDto<ReporteActionResponseDto>> DeleteAsync(
            Guid id);
    }
}