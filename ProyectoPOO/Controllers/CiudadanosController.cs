using Microsoft.AspNetCore.Mvc;
using ProyectoPOO.Dtos.Common;
using ProyectoPOO.Dtos.Ciudadanos;
using ProyectoPOO.Services.Ciudadanos;

namespace ProyectoPOO.Controllers
{
    [Route("api/ciudadanos")]
    [ApiController]
    public class CiudadanosController : ControllerBase
    {
        private readonly ICiudadanoService _service;

        public CiudadanosController(ICiudadanoService service)
        {
            _service = service;
        }

        // Obtener todos los ciudadanos.
        [HttpGet]
        public async Task<ActionResult<ResponseDto<PageDto<List<CiudadanoDto>>>>> GetAll(
            string searchTerm = "", int page = 1, int pageSize = 10)
        {
            var response = await _service.GetPageAsync(
                searchTerm, page, pageSize);

            return StatusCode(
                response.StatusCode,
                new ResponseDto<PageDto<List<CiudadanoDto>>>
                {
                    Status = response.Status,
                    Message = response.Message,
                    Data = response.Data
                });
        }

        // Consultar un ciudadano por su ID.
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseDto<CiudadanoOneDto>>> GetOne(
            Guid id)
        {
            var response = await _service.GetOneByIdAsync(id);

            return StatusCode(
                response.StatusCode,
                new ResponseDto<CiudadanoOneDto>
                {
                    Status = response.Status,
                    Message = response.Message,
                    Data = response.Data
                });
        }

        // Crear un ciudadano.
        [HttpPost]
        public async Task<ActionResult<ResponseDto<CiudadanoActionResponseDto>>> Post(
            [FromBody] CiudadanoCreateDto dto)
        {
            var response = await _service.CreateAsync(dto);

            return StatusCode(
                response.StatusCode,
                new ResponseDto<CiudadanoActionResponseDto>
                {
                    Status = response.Status,
                    Message = response.Message,
                    Data = response.Data
                });
        }

        // Editar un ciudadano.
        [HttpPut("{id}")]
        public async Task<ActionResult<ResponseDto<CiudadanoActionResponseDto>>> Put(
            Guid id, [FromBody] CiudadanoEditDto dto)
        {
            var response = await _service.EditAsync(id, dto);

            return StatusCode(
                response.StatusCode,
                new ResponseDto<CiudadanoActionResponseDto>
                {
                    Status = response.Status,
                    Message = response.Message,
                    Data = response.Data
                });
        }

        // Eliminar un ciudadano.
        [HttpDelete("{id}")]
        public async Task<ActionResult<ResponseDto<CiudadanoActionResponseDto>>> Delete(
            Guid id)
        {
            var response = await _service.DeleteAsync(id);

            return StatusCode(
                response.StatusCode,
                new ResponseDto<CiudadanoActionResponseDto>
                {
                    Status = response.Status,
                    Message = response.Message,
                    Data = response.Data
                });
        }
    }
}