using Microsoft.EntityFrameworkCore;
using FlotaAPI.Vehicles.Infrastructure.Persistance.EFC.Configuration.Extensions;
// Asegúrate de que las extensiones de SnakeCase estén aquí si son personalizadas
using FlotaAPI.Shared.Infrastructure.Persistance.EFC.Configuration.Extensions;

namespace FlotaAPI.Shared.Infrastructure.Persistance.EFC.Configuration;

/// <summary>
///      Application database context
/// </summary>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    // NO ES NECESARIO: El interceptor se inyecta en Program.cs
    // protected override void OnConfiguring(DbContextOptionsBuilder builder)
    // {
    //     // Remove: builder.AddCreatedUpdatedInterceptor();
    //     base.OnConfiguring(builder);
    // }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Vehicles Context
        builder.ApplyVehiclesConfiguration();

        // Asumiendo que esta es una extensión personalizada para usar snake_case
        builder.UseSnakeCaseNamingConvention();
    }
}