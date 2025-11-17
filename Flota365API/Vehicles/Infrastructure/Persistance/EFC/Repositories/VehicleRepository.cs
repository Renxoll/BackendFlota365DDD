using FlotaAPI.Vehicles.Domain.Model.Aggregates;
using FlotaAPI.Vehicles.Domain.Repositories;
using FlotaAPI.Shared.Infrastructure.Persistance.EFC.Repositories;
using Microsoft.EntityFrameworkCore;
using FlotaAPI.Shared.Infrastructure.Persistance.EFC.Configuration;

namespace FlotaAPI.Vehicles.Infrastructure.Persistance.EFC.Repositories;

/// <summary>
/// Vehicle repository implementation.
/// </summary>
public class VehicleRepository(AppDbContext context)
    // Hereda del BaseRepository<Vehicle> y de la interfaz IVehicleRepository
    : BaseRepository<Vehicle>(context), IVehicleRepository
{
    /// <inheritdoc />
    public async Task<Vehicle?> FindByLicensePlateAsync(string licensePlate)
    {
        // Búsqueda directa por la propiedad LicensePlate del agregado Vehicle
        return await Context.Set<Vehicle>()
            .Where(v => v.LicensePlate == licensePlate)
            .FirstOrDefaultAsync();
    }

    // Las operaciones CRUD (AddAsync, FindByIdAsync, etc.) se heredan de BaseRepository.
}