using Microsoft.EntityFrameworkCore;
using ProyectoPOO.Exceptions;
using ProyectoPOO.Dtos.Common;
using ProyectoPOO.Constants;

namespace ProyectoPOO.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Continuar con el procesamiento de la peticion.
                await _next(context);
            }
            catch (Exception ex)
            {
                // Verificar si la respuesta ya fue iniciada.
                if (context.Response.HasStarted)
                {
                    throw;
                }

                int statusCode;
                string message;

                // Identificar el tipo de excepcion.
                switch (ex)
                {
                    case BadRequestException:

                        statusCode = HttpStatusCodeConstant.BAD_REQUEST;
                        message = ex.Message;

                        break;

                    case ConflictException:

                        statusCode = HttpStatusCodeConstant.CONFLICT;
                        message = ex.Message;

                        break;

                    case DbUpdateException:

                        statusCode = HttpStatusCodeConstant.CONFLICT;
                        message = "Conflicto de integridad en la base de datos.";

                        break;

                    default:

                        statusCode = HttpStatusCodeConstant.INTERNAL_SERVER_ERROR;
                        message = "Error interno del servidor.";

                        _logger.LogError(ex, "Error no controlado");

                        break;
                }

                // Limpiar la respuesta anterior.
                context.Response.Clear();

                context.Response.StatusCode = statusCode;

                // Generar una respuesta JSON estandarizada.
                var response = new ResponseDto<object>
                {
                    StatusCode = statusCode,
                    Status = false,
                    Message = message,
                    Data = null
                };

                await context.Response.WriteAsJsonAsync(response);
            }
        }
    }
}