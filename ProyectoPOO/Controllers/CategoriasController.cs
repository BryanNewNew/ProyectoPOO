using Microsoft.AspNetCore.Mvc;
using ProyectoPOO.Dtos.Common;
using ProyectoPOO.Dtos.Categorias;
using ProyectoPOO.Services.Categorias;

namespace ProyectoPOO.Controllers
{
    [Route("api/categorias")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _service;

        public CategoriasController(ICategoriaService service)
        {
            _service = service;
        }

        // Obtener todas las categorias con paginacion.
        [HttpGet]
        public async Task<ActionResult<ResponseDto<PageDto<List<CategoriaDto>>>>> GetAll(
            string searchTerm = "", int page = 1, int pageSize = 10)
        {
            var response = await _service.GetPageAsync(
                searchTerm, page, pageSize);

            return StatusCode(
                response.StatusCode,
                new ResponseDto<PageDto<List<CategoriaDto>>>
                {
                    Status = response.Status,
                    Message = response.Message,
                    Data = response.Data
                });
        }

        // Obtener una categoria mediante su ID.
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseDto<CategoriaOneDto>>> GetOne(
            Guid id)
        {
            var response = await _service.GetOneByIdAsync(id);

            return StatusCode(
                response.StatusCode,
                new ResponseDto<CategoriaOneDto>
                {
                    Status = response.Status,
                    Message = response.Message,
                    Data = response.Data
                });
        }

        // Registrar una nueva categoria.
        [HttpPost]
        public async Task<ActionResult<ResponseDto<CategoriaActionResponseDto>>> Post(
            [FromBody] CategoriaCreateDto dto)
        {
            var response = await _service.CreateAsync(dto);

            return StatusCode(
                response.StatusCode,
                new ResponseDto<CategoriaActionResponseDto>
                {
                    Status = response.Status,
                    Message = response.Message,
                    Data = response.Data
                });
        }

        // Editar una categoria existente.
        [HttpPut("{id}")]
        public async Task<ActionResult<ResponseDto<CategoriaActionResponseDto>>> Put(
            Guid id, [FromBody] CategoriaEditDto dto)
        {
            var response = await _service.EditAsync(id, dto);

            return StatusCode(
                response.StatusCode,
                new ResponseDto<CategoriaActionResponseDto>
                {
                    Status = response.Status,
                    Message = response.Message,
                    Data = response.Data
                });
        }

        // Eliminar una categoria.
        [HttpDelete("{id}")]
        public async Task<ActionResult<ResponseDto<CategoriaActionResponseDto>>> Delete(
            Guid id)
        {
            var response = await _service.DeleteAsync(id);

            return StatusCode(
                response.StatusCode,
                new ResponseDto<CategoriaActionResponseDto>
                {
                    Status = response.Status,
                    Message = response.Message,
                    Data = response.Data
                });
        }
    }
}