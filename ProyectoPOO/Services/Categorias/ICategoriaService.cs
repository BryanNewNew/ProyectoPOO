using ProyectoPOO.Dtos.Common;
using ProyectoPOO.Dtos.Categorias;

namespace ProyectoPOO.Services.Categorias
{
    public interface ICategoriaService
    {
        Task<ResponseDto<PageDto<List<CategoriaDto>>>> GetPageAsync(
            string searchTerm = "", int page = 1, int pageSize = 10);

        Task<ResponseDto<CategoriaOneDto>> GetOneByIdAsync(Guid id);

        Task<ResponseDto<CategoriaActionResponseDto>> CreateAsync(
            CategoriaCreateDto dto);

        Task<ResponseDto<CategoriaActionResponseDto>> EditAsync(
            Guid id, CategoriaEditDto dto);

        Task<ResponseDto<CategoriaActionResponseDto>> DeleteAsync(Guid id);
    }
}