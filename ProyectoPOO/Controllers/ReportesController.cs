using Microsoft.AspNetCore.Mvc;
using ProyectoPOO.Dtos.Common;
using ProyectoPOO.Dtos.Reportes;
using ProyectoPOO.Services.Reportes;

namespace ProyectoPOO.Controllers
{
    [Route("api/reportes")]
    [ApiController]
    public class ReportesController : ControllerBase
    {
        private readonly IReporteService _service;

        public ReportesController(IReporteService service)
        {
            _service = service;
        }

        // Obtener todos los reportes con paginacion.
        [HttpGet]
        public async Task<ActionResult<ResponseDto<PageDto<List<ReporteDto>>>>> GetAll(
            string searchTerm = "", int page = 1, int pageSize = 10)
        {
            var response = await _service.GetPageAsync(
                searchTerm, page, pageSize);

            return StatusCode(
                response.StatusCode,
                new ResponseDto<PageDto<List<ReporteDto>>>
                {
                    Status = response.Status,
                    Message = response.Message,
                    Data = response.Data
                });
        }

        // Consultar un reporte por su ID.
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseDto<ReporteOneDto>>> GetOne(
            Guid id)
        {
            var response = await _service.GetOneByIdAsync(id);

            return StatusCode(
                response.StatusCode,
                new ResponseDto<ReporteOneDto>
                {
                    Status = response.Status,
                    Message = response.Message,
                    Data = response.Data
                });
        }

        // Registrar un nuevo reporte.
        [HttpPost]
        public async Task<ActionResult<ResponseDto<ReporteActionResponseDto>>> Post(
            [FromBody] ReporteCreateDto dto)
        {
            var response = await _service.CreateAsync(dto);

            return StatusCode(
                response.StatusCode,
                new ResponseDto<ReporteActionResponseDto>
                {
                    Status = response.Status,
                    Message = response.Message,
                    Data = response.Data
                });
        }

        // Editar los datos y el estado de un reporte.
        [HttpPut("{id}")]
        public async Task<ActionResult<ResponseDto<ReporteActionResponseDto>>> Put(
            Guid id, [FromBody] ReporteEditDto dto)
        {
            var response = await _service.EditAsync(id, dto);

            return StatusCode(
                response.StatusCode,
                new ResponseDto<ReporteActionResponseDto>
                {
                    Status = response.Status,
                    Message = response.Message,
                    Data = response.Data
                });
        }

        // Eliminar un reporte.
        [HttpDelete("{id}")]
        public async Task<ActionResult<ResponseDto<ReporteActionResponseDto>>> Delete(
            Guid id)
        {
            var response = await _service.DeleteAsync(id);

            return StatusCode(
                response.StatusCode,
                new ResponseDto<ReporteActionResponseDto>
                {
                    Status = response.Status,
                    Message = response.Message,
                    Data = response.Data
                });
        }
    }
}