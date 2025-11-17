using FlotaAPI.Shared.Infrastructure.Interfaces.ASP.Middlewares;
using Microsoft.AspNetCore.Builder;

namespace FlotaAPI.Shared.Infrastructure.Interfaces.ASP.Configuration.Extensions;

/// <summary>
/// Extension method to add RequestAuthorizationMiddleware to the pipeline.
/// </summary>
public static class RequestAuthorizationMiddlewareExtensions
{
    /// <summary>
    /// Adds the custom authorization middleware to the pipeline.
    /// </summary>
    public static IApplicationBuilder UseRequestAuthorization(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RequestAuthorizationMiddleware>();
    }
}