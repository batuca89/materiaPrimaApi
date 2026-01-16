
using Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Materia_prima.Common.Middleware
{
    public class GlobalExceptionHandlerMiddleware
    {

        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

        public GlobalExceptionHandlerMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            _logger.LogError(exception, "Ha ocurrido una excepción: {Message}", exception.Message);

            var response = context.Response;
            response.ContentType = "application/json";

            var problemDetails = new ProblemDetails();

            switch (exception)
            {
                case NotFoundException notFoundEx:
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    problemDetails.Status = (int)HttpStatusCode.NotFound;
                    problemDetails.Title = "Recurso no encontrado";
                    problemDetails.Detail = notFoundEx.Message;
                    break;

                case NombreDuplicadoException duplicate:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    problemDetails.Status = (int)HttpStatusCode.BadRequest;
                    problemDetails.Title = "Recurso Duplicado";
                    problemDetails.Detail = duplicate.Message;
                    break;

                case SqlException sqlEx when sqlEx.Number == -1 || sqlEx.Number == 2 || sqlEx.Number == 53:
                    // Estos números de error específicos son de "Servidor no encontrado o inaccesible"
                    response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
                    problemDetails.Title = "Servidor de base de datos no disponible";
                    problemDetails.Detail = "Estamos experimentando problemas de conexión. Reintente en unos minutos.";
                    break;

                case DbUpdateException:
                    // Error al intentar guardar (posiblemente datos mal formados que pasaron la validación)
                    response.StatusCode = (int)HttpStatusCode.Conflict;
                    problemDetails.Title = "Error al actualizar la base de datos";
                    problemDetails.Detail = "No se pudo guardar el registro. Verifique que los datos cumplan con las reglas de integridad.";
                    break;

                case InvalidOperationException invOpEx:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    problemDetails.Status = (int)HttpStatusCode.BadRequest;
                    problemDetails.Title = "Operación inválida";
                    problemDetails.Detail = invOpEx.Message;
                    break;

                default:
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    problemDetails.Status = (int)HttpStatusCode.InternalServerError;
                    problemDetails.Title = "Error interno del servidor";
                    problemDetails.Detail = "Ha ocurrido un error inesperado,  contacte con el administrador ";
                    break;
            }

            await response.WriteAsJsonAsync(problemDetails);
        }
    }

}
