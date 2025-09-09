using Microsoft.AspNetCore.Mvc.Filters;
using SistemaGestionEscolar.Services;

namespace SistemaGestionEscolar.Filters
{
    public class BitacoraFilter : ActionFilterAttribute
    {
        public override async Task OnActionExecutedAsync(ActionExecutedContext context)
        {
            // Solo registrar para usuarios autenticados
            if (!context.HttpContext.User.Identity.IsAuthenticated)
            {
                await base.OnActionExecutedAsync(context);
                return;
            }

            var bitacoraService = context.HttpContext.RequestServices.GetService<IBitacoraService>();
            if (bitacoraService == null)
            {
                await base.OnActionExecutedAsync(context);
                return;
            }

            var userIdClaim = context.HttpContext.User.FindFirst("UserId")?.Value;
            if (!int.TryParse(userIdClaim, out int userId))
            {
                await base.OnActionExecutedAsync(context);
                return;
            }

            // Obtener información de la acción
            var controller = context.RouteData.Values["Controller"]?.ToString();
            var action = context.RouteData.Values["Action"]?.ToString();
            var method = context.HttpContext.Request.Method;

            // Solo registrar acciones importantes (GET para consultas, POST para modificaciones)
            if (method == "GET" || method == "POST")
            {
                var descripcion = $"Acceso a {controller}/{action} via {method}";

                var parametros = new
                {
                    Controller = controller,
                    Action = action,
                    Method = method,
                    UserAgent = context.HttpContext.Request.Headers["User-Agent"].ToString(),
                    IpAddress = context.HttpContext.Connection.RemoteIpAddress?.ToString()
                };

                try
                {
                    await bitacoraService.RegistrarConsultaAsync(userId, descripcion, parametros);
                }
                catch (Exception ex)
                {
                    // Log error but don't break the request
                    Console.WriteLine($"Error registrando en bitácora: {ex.Message}");
                }
            }

            await base.OnActionExecutedAsync(context);
        }
    }
}
