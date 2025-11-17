using FlotaAPI.Vehicles.Domain.Model.Aggregates;
using FlotaAPI.Vehicles.Interfaces.REST.Resources;

namespace FlotaAPI.Vehicles.Interfaces.REST.Transform;

/// <summary>
/// Assembler class to convert Vehicle entity to VehicleResource 
/// </summary>
public static class VehicleResourceFromEntityAssembler
{
    /// <summary>
    /// Convert Vehicle entity to VehicleResource 
    /// </summary>
    /// <param name="entity">
    /// <see cref="Vehicle"/> entity to convert
    /// </param>
    /// <returns>
    /// <see cref="VehicleResource"/> converted from <see cref="Vehicle"/> entity
    /// </returns>
    public static VehicleResource ToResourceFromEntity(Vehicle entity)
    {
        return new VehicleResource(
            entity.Id,
            entity.LicensePlate,
            entity.Brand,
            entity.Model,
            entity.Year,
            entity.Mileage,
            entity.Status,
            entity.StatusName,
            entity.FleetId,
            entity.FleetName,
            entity.DriverId,
            entity.DriverName,
            entity.LastServiceDate,
            entity.NextServiceDate
        );
    }
}
