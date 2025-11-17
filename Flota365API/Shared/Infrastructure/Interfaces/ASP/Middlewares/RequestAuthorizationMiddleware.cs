using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace FlotaAPI.Shared.Infrastructure.Interfaces.ASP.Middlewares;

/// <summary>
/// Middleware to handle request authorization.
/// (Este es un placeholder, tu lógica de IAM debería expandir esto)
/// </summary>
public class RequestAuthorizationMiddleware(RequestDelegate next)
{
    public async Task Invoke(HttpContext context)
    {
        // Aquí iría la lógica para validar el token de autorización
        // Por ahora, solo pasa la solicitud al siguiente middleware
        await next(context);
    }
}