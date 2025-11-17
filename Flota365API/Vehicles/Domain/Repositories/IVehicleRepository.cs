using FlotaAPI.Vehicles.Domain.Model.Aggregates;
using FlotaAPI.Shared.Domain.Repositories;

namespace FlotaAPI.Vehicles.Domain.Repositories;

/// <summary>
/// Vehicle repository interface 
/// </summary>
public interface IVehicleRepository : IBaseRepository<Vehicle>
{
    /// <summary>
    /// Find a vehicle by license plate 
    /// </summary>
    /// <param name="licensePlate">
    /// The license plate to search for
    /// </param>
    /// <returns>
    /// The <see cref="Vehicle"/> if found, otherwise null
    /// </returns>
    Task<Vehicle?> FindByLicensePlateAsync(string licensePlate);
}
